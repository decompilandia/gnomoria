#!/usr/bin/env python3
"""Probe the local SDL offscreen GL path, without starting the game or audio."""
import ctypes as c
import json
import os
from pathlib import Path

os.environ['SDL_VIDEODRIVER'] = 'offscreen'
os.environ['LIBGL_ALWAYS_SOFTWARE'] = '1'
report = {'driver': 'offscreen', 'software_gl': True, 'game_started': False}
try:
    library = next(Path('/usr/lib/x86_64-linux-gnu').glob('libSDL2-2.0.so.0.*'))
    sdl = c.CDLL(str(library))
    sdl.SDL_GetError.restype = c.c_char_p
    sdl.SDL_CreateWindow.restype = c.c_void_p
    sdl.SDL_GL_CreateContext.restype = c.c_void_p
    sdl.SDL_GL_CreateContext.argtypes = [c.c_void_p]
    sdl.SDL_GL_GetProcAddress.restype = c.c_void_p
    sdl.SDL_GL_GetProcAddress.argtypes = [c.c_char_p]
    report['sdl_init'] = sdl.SDL_Init(32)
    sdl.SDL_GL_SetAttribute(17, 2)
    sdl.SDL_GL_SetAttribute(18, 1)
    window = sdl.SDL_CreateWindow(b'Gnomoria touch render probe', 0, 0, 64, 64, 2 | 8)
    report['window_created'] = bool(window)
    if not window:
        report['error'] = sdl.SDL_GetError().decode(errors='replace')
    else:
        context = sdl.SDL_GL_CreateContext(window)
        report['context_created'] = bool(context)
        if context:
            pointer = sdl.SDL_GL_GetProcAddress(b'glGetString')
            if pointer:
                version = c.CFUNCTYPE(c.c_char_p, c.c_uint)(pointer)(0x1F02)
                if version:
                    report['gl_version'] = version.decode(errors='replace')
        if not report.get('gl_version'):
            report['error'] = sdl.SDL_GetError().decode(errors='replace')
    sdl.SDL_Quit()
except Exception as error:
    report['error'] = str(error)
print(json.dumps(report, indent=2))
raise SystemExit(0 if report.get('gl_version') else 2)
