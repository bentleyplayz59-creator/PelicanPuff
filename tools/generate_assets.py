#!/usr/bin/env python3
"""Generate PelicanPuff sprite PNGs (run in CI; the push tools only handle text files).

Usage: python tools/generate_assets.py <output_dir>
"""
import os
import sys

from PIL import Image

PALETTE = {
    ".": (0, 0, 0, 0),
    "K": (43, 29, 20, 255),     # outline
    "W": (244, 241, 230, 255),  # body
    "S": (201, 196, 176, 255),  # body shade
    "Y": (242, 182, 48, 255),   # beak yellow
    "O": (217, 130, 43, 255),   # beak orange
    "B": (74, 163, 217, 255),   # window blue
    "G": (107, 212, 107, 255),  # charge LED
}

# 16x16 inventory icon: a pelican-beak-topped pocket gadget with a charge window.
DEVICE = [
    "................",
    "......KKKK......",
    ".....KYYYYK.....",
    ".....KYOOYK.....",
    "....KKKKKKKK....",
    "....KWWWWWSK....",
    "....KWWWWWSK....",
    "....KWBBBWSK....",
    "....KWBGBWSK....",
    "....KWBBBWSK....",
    "....KWWWWWSK....",
    "....KWWWWWSK....",
    "....KSSSSSSK....",
    "....KKKKKKKK....",
    "................",
    "................",
]


def render(rows):
    assert len(rows) == 16, len(rows)
    img = Image.new("RGBA", (16, 16))
    for y, row in enumerate(rows):
        assert len(row) == 16, (y, len(row))
        for x, ch in enumerate(row):
            img.putpixel((x, y), PALETTE[ch])
    return img


def main():
    out_dir = sys.argv[1] if len(sys.argv) > 1 else "assets"
    os.makedirs(out_dir, exist_ok=True)
    path = os.path.join(out_dir, "device.png")
    render(DEVICE).save(path)
    img = Image.open(path)
    assert img.size == (16, 16), img.size
    print("wrote", path, img.size)


if __name__ == "__main__":
    main()
