namespace DoBis.OCR.Domain.Enums;

/// <summary>Document types the API recognises. Anything else is Generic.</summary>
public enum DocumentType
{
    Generic,

    // Personal
    Passport,
    EmiratesId,
    IdCard,
    ResidenceVisa,
    DrivingLicense,
    VehicleRegistration,
    SalaryCertificate,
    LabourContract,
    TenancyContract,
    UtilityBill,
    BankStatement,

    // Business
    TradeLicense,
    VatCertificate,
    TaxInvoice,
    Invoice,
    CreditNote,
    Receipt,
    Quotation,
    PurchaseOrder,
    DeliveryNote
}
