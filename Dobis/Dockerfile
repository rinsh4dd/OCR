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

# ── Legacy libraries ──────────────────────────────────────────────────────────
# OpenCvSharp's Linux native library was built against Ubuntu 22.04-era libraries
# (Tesseract 4, FFmpeg 4, OpenEXR 2.5, GTK 2 and others). Copy its dependency tree
# into /opt/legacy-tess so the Ubuntu 24.04 runtime's own libraries stay untouched.
FROM ubuntu:22.04 AS legacy
RUN apt-get update && apt-get install -y --no-install-recommends \
    libtesseract4 libgtk2.0-0 libavcodec58 libavformat58 libavutil56 libswscale5 \
    libdc1394-25 libopenexr25 libopenjp2-7 libtiff5 libpng16-16 ocl-icd-libopencl1 \
    && rm -rf /var/lib/apt/lists/*
COPY --from=build /app/publish/libOpenCvSharpExtern.so /tmp/
RUN mkdir /legacy \
    && ldd /tmp/libOpenCvSharpExtern.so > /tmp/ldd.txt \
    && ! grep -q 'not found' /tmp/ldd.txt \
    && awk '/=>/ && $3 ~ /^\// {print $3}' /tmp/ldd.txt \
       | grep -v -E '/(libc|libm|libpthread|libdl|librt|libgcc_s|libstdc\+\+|ld-linux[^/]*)\.so[^/]*$' \
       | xargs -I{} cp -L {} /legacy/ \
    && ls /legacy | wc -l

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
