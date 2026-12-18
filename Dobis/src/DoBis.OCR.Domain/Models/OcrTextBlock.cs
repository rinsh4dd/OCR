namespace DoBis.OCR.Domain.Models;

public record OcrTextBlock(string Text, float Confidence, BoundingBox Box, int Page = 1);
