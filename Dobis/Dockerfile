# ── Build ─────────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY DoBis.OCR.slnx .
COPY src/ src/

RUN dotnet publish src/DoBis.OCR.API/DoBis.OCR.API.csproj \
    -c Release -r linux-x64 --no-self-contained \
    -o /app/publish

# ── Runtime ───────────────────────────────────────────────────────────────────
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Native libs: Tesseract, OpenCV, PaddleOCR
RUN apt-get update && apt-get install -y --no-install-recommends \
    libtesseract5 libleptonica6 \
    libgomp1 libgl1 libglib2.0-0 libgdiplus \
    curl \
    && rm -rf /var/lib/apt/lists/*

# Tesseract language models (gitignored because of size — downloaded here)
RUN mkdir -p tessdata \
    && curl -fsSL https://github.com/tesseract-ocr/tessdata_best/raw/main/eng.traineddata \
       -o tessdata/eng.traineddata \
    && curl -fsSL https://github.com/Shreeshrii/tessdata_ocrb/raw/main/ocrb.traineddata \
       -o tessdata/ocrb.traineddata

COPY --from=build /app/publish .

ENV ASPNETCORE_ENVIRONMENT=Production

# Render sets $PORT at runtime; shell-form CMD expands it
CMD ASPNETCORE_URLS=http://+:${PORT:-8080} dotnet DoBis.OCR.API.dll
