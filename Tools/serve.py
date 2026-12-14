"""Serve the committed WebGL build locally using only Python's standard library."""
from http.server import ThreadingHTTPServer, SimpleHTTPRequestHandler
from functools import partial
from pathlib import Path
import argparse
import webbrowser

parser = argparse.ArgumentParser(description=__doc__)
parser.add_argument('--port', type=int, default=8080)
parser.add_argument('--no-browser', action='store_true')
args = parser.parse_args()
build = Path(__file__).resolve().parents[1] / 'Build' / 'WebGL'
if not (build / 'index.html').exists():
    raise SystemExit('Build/WebGL/index.html is missing. Build the project in Unity first.')
handler = partial(SimpleHTTPRequestHandler, directory=str(build))
try:
    server = ThreadingHTTPServer(('127.0.0.1', args.port), handler)
except OSError as error:
    raise SystemExit(f'Cannot start the local server: {error}. Try --port 8081.')
url = f'http://127.0.0.1:{args.port}/'
print(f'Classic Reels: {url}\nKeep this window open. Press Ctrl+C to stop.', flush=True)
if not args.no_browser:
    webbrowser.open(url)
try:
    server.serve_forever()
except KeyboardInterrupt:
    pass
finally:
    server.server_close()
