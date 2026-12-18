#!/bin/bash
# Запускает виртуальный экран + VNC + noVNC (браузер) и само Avalonia-приложение
set -e
export DISPLAY=:99 NO_AT_BRIDGE=1

Xvfb :99 -screen 0 1280x800x24 -ac +extension GLX +render -noreset &
until [ -e /tmp/.X11-unix/X99 ]; do sleep 0.2; done

openbox &
x11vnc -display :99 -forever -shared -nopw -rfbport 5900 -quiet &
ln -sf /usr/share/novnc/vnc.html /usr/share/novnc/index.html
websockify --web /usr/share/novnc 6080 localhost:5900 &

echo "=========================================================="
echo " Приложение: http://localhost:6080/vnc.html?autoconnect=true&resize=scale"
echo "=========================================================="
exec dotnet /app/PickupPointApp.dll
