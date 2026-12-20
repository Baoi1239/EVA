"""Optional read-only development view served on the pose server's loopback port."""
from datetime import datetime
from http import HTTPStatus
from http.cookies import CookieError, SimpleCookie
import secrets

import cv2
from websockets.datastructures import Headers
from websockets.http11 import Response

from person_tracker import visible


PAGE = """<!doctype html>
<html lang="de"><meta charset="utf-8"><title>EVA Posevorschau</title>
<style>
body { background:#151922; color:#f1f3f6; font:16px system-ui; margin:2rem }
canvas { display:block; max-width:100%; margin:1rem 0 }
</style>
<h1>EVA Posevorschau</h1>
<p id="status" role="status">Warte auf Kamerabilder</p>
<canvas id="preview" hidden></canvas>
<button id="save" disabled>Standbild speichern</button>
<script>
const canvas = document.querySelector('#preview');
const status = document.querySelector('#status');
const save = document.querySelector('#save');
async function refresh() {
  try {
    const response = await fetch('/preview/frame.png', {cache: 'no-store'});
    if (!response.ok) throw new Error();
    const image = await createImageBitmap(await response.blob());
    canvas.width = image.width;
    canvas.height = image.height;
    canvas.getContext('2d').drawImage(image, 0, 0);
    image.close();
    canvas.hidden = false;
    save.disabled = false;
    status.textContent = '';
  } catch {
    canvas.hidden = true;
    save.disabled = true;
    canvas.width = 0;
    status.textContent = 'Warte auf Kamerabilder';
  } finally {
    setTimeout(refresh, 120);
  }
}
save.onclick = () => {
  const link = document.createElement('a');
  link.download = 'eva-pose.png';
  link.href = canvas.toDataURL('image/png');
  link.click();
};
refresh();
</script></html>"""


def render_frame(frame, poses, edges, selected, matched, progress, target, captured_at):
    preview = frame.copy()
    height, width = preview.shape[:2]
    for index, pose in enumerate(poses):
        color = (80, 235, 100) if index == selected else (220, 180, 95)
        points = {i: (round(p.x * (width - 1)), round(p.y * (height - 1)))
                  for i, p in enumerate(pose) if visible(p)}
        for edge in edges:
            if edge.start in points and edge.end in points:
                cv2.line(preview, points[edge.start], points[edge.end], color, 2, cv2.LINE_AA)
        for point in points.values():
            cv2.circle(preview, point, 3, color, -1, cv2.LINE_AA)
        if index in matched and (anchor := points.get(11)):
            label = f"Zielperson {matched[index]}" if index == selected else str(matched[index])
            if target is None:
                label += f"  {progress.get(index, 0):.0%}"
            cv2.putText(preview, label, anchor, cv2.FONT_HERSHEY_SIMPLEX, .55, color, 2)
    if selected is not None:
        message = f"Zielperson {target}"
    elif target is not None:
        message = "Pause: Zuordnung unklar oder Zielperson verdeckt"
    else:
        message = "Auswahl: Eine Hand 1 Sekunde heben"
    cv2.rectangle(preview, (0, 0), (width, 52), (25, 25, 25), -1)
    for y, line in ((20, message), (42, datetime.fromtimestamp(captured_at).isoformat(timespec="milliseconds"))):
        cv2.putText(preview, line, (10, y), cv2.FONT_HERSHEY_SIMPLEX, .48, (255, 255, 255), 1)
    ok, encoded = cv2.imencode(".png", preview, [cv2.IMWRITE_PNG_COMPRESSION, 1])
    return encoded.tobytes() if ok else None


LOGIN_PAGE = """<!doctype html><html lang="de"><meta charset="utf-8">
<title>EVA Posevorschau</title><p id="info">Vorschau wird geöffnet …</p>
<script>
const key = location.hash.slice(1);
history.replaceState(null, '', '/preview/open');
fetch('/preview/session', {
  headers: {Authorization: 'Bearer ' + key}, cache: 'no-store'
}).then(response => {
  if (!response.ok) throw new Error();
  location.replace('/preview');
}).catch(() => {
  document.querySelector('#info').textContent = 'Bitte aktuellen Link aus dem Terminal öffnen.';
});
</script></html>"""


def preview_routes(service, login_key):
    session = secrets.token_urlsafe(32)

    def response(content_type, body):
        return Response(200, "OK", Headers({
            "Content-Type": content_type, "Cache-Control": "no-store",
            "Referrer-Policy": "no-referrer", "Cross-Origin-Resource-Policy": "same-origin",
            "Content-Security-Policy": "default-src 'none'; script-src 'unsafe-inline'; "
                                       "style-src 'unsafe-inline'; connect-src 'self'; frame-ancestors 'none'",
            "Content-Length": str(len(body)), "Connection": "close",
        }), body)

    def handle(connection, request):
        if request.path == "/preview/open":
            return response("text/html; charset=utf-8", LOGIN_PAGE.encode())
        if request.path == "/preview/session":
            if request.headers.get_all("Authorization") == ["Bearer " + login_key]:
                reply = response("text/plain", b"OK")
                reply.headers["Set-Cookie"] = (
                    f"eva_preview={session}; Path=/preview; HttpOnly; SameSite=Strict")
                return reply
            return connection.respond(HTTPStatus.FORBIDDEN, "Link ungueltig")
        cookies = SimpleCookie()
        try:
            cookies.load("; ".join(request.headers.get_all("Cookie")))
        except CookieError:
            cookies.clear()
        if "eva_preview" not in cookies or cookies["eva_preview"].value != session:
            return connection.respond(HTTPStatus.FORBIDDEN, "Link aus dem Terminal verwenden")
        if request.path == "/preview":
            return response("text/html; charset=utf-8", PAGE.encode())
        if request.path == "/preview/frame.png":
            worker = service.worker
            frame = worker.preview_frame if worker and not worker.stop_event.is_set() else None
            if frame is None:
                return connection.respond(HTTPStatus.SERVICE_UNAVAILABLE, "Warte auf Kamerabilder")
            return response("image/png", frame)
        return connection.respond(HTTPStatus.NOT_FOUND, "Unbekannter Pfad")

    return handle
