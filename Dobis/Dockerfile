# ── Build ─────────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY DoBis.OCR.slnx .
COPY src/ src/

RUN dotnet publish src/DoBis.OCR.API/DoBis.OCR.API.csproj \
    -c Release -r linux-x64 --no-self-contained \
    -o /app/publish

RUN for pkg in opencvsharp4.runtime.linux-x64 sdcb.paddleinference.runtime.linux-x64; do \
        find /root/.nuget/packages/$pkg -name '*.so*' -exec cp {} /app/publish/ \; ; \
    done \
    && test -f /app/publish/libOpenCvSharpExtern.so

# ── Legacy Tesseract 4 ────────────────────────────────────────────────────────
# OpenCV's native library links against libtesseract.so.4, which Ubuntu 24.04 does not ship.
# Only its dependency chain is copied, so the Tesseract 5 setup in the runtime stage is unaffected.
FROM ubuntu:22.04 AS legacy
RUN apt-get update && apt-get install -y --no-install-recommends libtesseract4 \
    && rm -rf /var/lib/apt/lists/*
RUN mkdir /legacy \
    && cp -L /usr/lib/x86_64-linux-gnu/libtesseract.so.4 /legacy/ \
    && ldd /usr/lib/x86_64-linux-gnu/libtesseract.so.4 \
       | awk '/=>/ {print $3}' \
       | grep -v -E '/(libc|libm|libpthread|libdl|librt|libgcc_s|libstdc\+\+|libgomp|ld-linux[^/]*)\.so[^/]*$' \
       | xargs -I{} cp -L {} /legacy/

# ── Runtime ───────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

RUN apt-get update && apt-get install -y --no-install-recommends \
    tesseract-ocr \
    libgomp1 libgl1 libglib2.0-0 libgdiplus \
    curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=legacy /legacy /opt/legacy-tess

# Tesseract eng model is downloaded here; ocrb ships in the repo and arrives with the publish output
RUN mkdir -p tessdata \
    && curl -fsSL https://github.com/tesseract-ocr/tessdata_best/raw/main/eng.traineddata \
       -o tessdata/eng.traineddata

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production
ENV LD_LIBRARY_PATH=/app:/opt/legacy-tess

# Render sets $PORT at runtime; shell-form CMD expands it
CMD ASPNETCORE_URLS=http://+:${PORT:-8080} dotnet DoBis.OCR.API.dll
