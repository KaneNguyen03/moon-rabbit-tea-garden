import json
import time
import urllib.parse
import urllib.request
import uuid
from pathlib import Path

SERVER = "http://127.0.0.1:8188"


def post(path, payload):
    req = urllib.request.Request(SERVER + path, data=json.dumps(payload).encode(), headers={"Content-Type": "application/json"})
    return json.loads(urllib.request.urlopen(req).read())


def get(path):
    return urllib.request.urlopen(SERVER + path).read()


def upload(path):
    path = Path(path)
    boundary = uuid.uuid4().hex
    body = (
        f"--{boundary}\r\nContent-Disposition: form-data; name=\"image\"; filename=\"{path.name}\"\r\n"
        f"Content-Type: image/png\r\n\r\n"
    ).encode() + path.read_bytes() + (
        f"\r\n--{boundary}\r\nContent-Disposition: form-data; name=\"overwrite\"\r\n\r\ntrue\r\n--{boundary}--\r\n"
    ).encode()
    req = urllib.request.Request(SERVER + "/upload/image", data=body, headers={"Content-Type": f"multipart/form-data; boundary={boundary}"})
    return json.loads(urllib.request.urlopen(req).read())["name"]


def run(workflow):
    pid = post("/prompt", {"prompt": workflow})["prompt_id"]
    t0 = time.time()
    while True:
        hist = json.loads(get("/history/" + pid))
        if pid in hist:
            break
        time.sleep(1)
    wall = time.time() - t0
    entry = hist[pid]
    status = entry.get("status", {})
    if status.get("status_str") != "success":
        raise RuntimeError(json.dumps(status)[:3000])
    start = end = None
    for kind, data in status.get("messages", []):
        if kind == "execution_start":
            start = data["timestamp"]
        if kind == "execution_success":
            end = data["timestamp"]
    exec_s = (end - start) / 1000 if start and end else wall
    files = {}
    for node_id, out in entry["outputs"].items():
        for img in out.get("images", []):
            q = urllib.parse.urlencode({"filename": img["filename"], "subfolder": img["subfolder"], "type": img["type"]})
            files.setdefault(node_id, []).append((img["filename"], get("/view?" + q)))
    return exec_s, wall, files
