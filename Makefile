# Gnomoria - builds nativos
# Desktop: .NET 8 + MonoGame DesktopGL. Android: MonoGame Android arm64.
# Content do jogo nao fica no git: aponte CONTENT pra pasta Content da sua copia.
DOTNET ?= dotnet
CONTENT ?= ../gnomoria/game/Content
DIST ?= dist
PUBLISH = $(DOTNET) publish Gnomoria/Gnomoria.csproj -c Release --self-contained true -p:PublishSingleFile=false --nologo

.PHONY: linux windows mac mac-arm android clean
linux:
	$(PUBLISH) -r linux-x64 -o $(DIST)/linux-x64
	@test -d "$(CONTENT)" && cp -r "$(CONTENT)" $(DIST)/linux-x64/Content || echo "AVISO: Content nao encontrado em $(CONTENT) - copie manualmente pra $(DIST)/linux-x64/Content"

windows:
	$(PUBLISH) -r win-x64 -o $(DIST)/win-x64
	@test -d "$(CONTENT)" && cp -r "$(CONTENT)" $(DIST)/win-x64/Content || echo "AVISO: Content nao encontrado em $(CONTENT) - copie manualmente pra $(DIST)/win-x64/Content"

mac:
	$(PUBLISH) -r osx-x64 -o $(DIST)/osx-x64
	@test -d "$(CONTENT)" && cp -r "$(CONTENT)" $(DIST)/osx-x64/Content || echo "AVISO: Content nao encontrado em $(CONTENT) - copie manualmente pra $(DIST)/osx-x64/Content"

mac-arm:
	$(PUBLISH) -r osx-arm64 -o $(DIST)/osx-arm64
	@test -d "$(CONTENT)" && cp -r "$(CONTENT)" $(DIST)/osx-arm64/Content || echo "AVISO: Content nao encontrado em $(CONTENT) - copie manualmente pra $(DIST)/osx-arm64/Content"

android:
	$(DOTNET) build Gnomoria.Android/Gnomoria.Android.csproj -c Release --nologo
	@mkdir -p $(DIST) && cp Gnomoria.Android/bin/Release/net8.0-android/android-arm64/com.robotronic.gnomoria-Signed.apk $(DIST)/gnomoria-arm64.apk && echo "APK: $(DIST)/gnomoria-arm64.apk"

clean:
	rm -rf $(DIST)
