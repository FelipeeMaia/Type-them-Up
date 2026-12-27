"""Builds the startup logo from the One Bolt Short brand files: robot on top, name below.

The brand SVGs are the source; nothing is redrawn here.
Usage: python Tools/generate_splash_logo.py <brand folder>
Needs Microsoft Edge (or Chrome in the BROWSER variable) to render the SVG.
"""
import os
import re
import subprocess
import sys
import tempfile
from pathlib import Path

OUTPUT = Path(__file__).resolve().parent.parent / "Assets/Project/Art/StudioLogo.png"
BROWSER = os.environ.get("BROWSER", r"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe")

WIDTH, HEIGHT = 1360, 800
NAME_BOX = (130, 172, 1628, 136)  # The letters inside the banner, without its margins.
NAME_WIDTH = 1320
ROBOT_HEIGHT = 590
GAP = 84


def read_svg(path):
    text = path.read_text(encoding="utf-8")
    body = re.search(r"<svg[^>]*>(.*)</svg>", text, re.S).group(1)
    view_box = [float(n) for n in re.search(r'viewBox="([^"]+)"', text).group(1).split()]
    return re.sub(r"<title>.*?</title>", "", body), view_box


def place(body, box, x, y, width, height):
    return (f'<svg x="{x}" y="{y}" width="{width}" height="{height}" '
            f'viewBox="{" ".join(map(str, box))}">{body}</svg>')


def main(brand):
    robot, robot_box = read_svg(brand / "obs-robo-transparente.svg")
    banner, _ = read_svg(brand / "obs-banner-escuro.svg")
    # The splash screen has its own background color, so the banner's goes away.
    name, removed = re.subn(r'<rect x="0" y="0" width="1920" height="480"[^>]*/>', "", banner)
    if removed != 1:
        sys.exit("The banner background was not found; did the SVG change?")

    robot_width = ROBOT_HEIGHT * robot_box[2] / robot_box[3]
    name_height = NAME_WIDTH * NAME_BOX[3] / NAME_BOX[2]
    top = (HEIGHT - ROBOT_HEIGHT - GAP - name_height) / 2
    svg = (f'<svg xmlns="http://www.w3.org/2000/svg" width="{WIDTH}" height="{HEIGHT}">'
           + place(robot, robot_box, (WIDTH - robot_width) / 2, top, robot_width, ROBOT_HEIGHT)
           + place(name, NAME_BOX, (WIDTH - NAME_WIDTH) / 2, top + ROBOT_HEIGHT + GAP, NAME_WIDTH, name_height)
           + "</svg>")

    with tempfile.TemporaryDirectory(ignore_cleanup_errors=True) as folder:
        page = Path(folder) / "logo.html"
        page.write_text(f'<body style="margin:0;overflow:hidden">{svg}</body>', encoding="utf-8")
        OUTPUT.unlink(missing_ok=True)
        subprocess.run([BROWSER, "--headless=new", "--disable-gpu", "--hide-scrollbars",
                        f"--user-data-dir={folder}/profile", "--force-device-scale-factor=1",
                        "--default-background-color=00000000", f"--window-size={WIDTH},{HEIGHT}",
                        f"--screenshot={OUTPUT}", page.as_uri()], check=True, capture_output=True, timeout=60)
    print(OUTPUT)


if __name__ == "__main__":
    if len(sys.argv) != 2:
        sys.exit(__doc__)
    main(Path(sys.argv[1]))
