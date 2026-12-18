using DoBis.OCR.Domain.Enums;

namespace DoBis.OCR.Application.Catalog;

/// <summary>
/// UAE document types: how to recognise them (keywords) and which keys they normally carry.
/// Weight 5 = the document's own title, 2-3 = typical wording, 1 = weak hint.
/// </summary>
public static class DocumentTypeCatalog
{
    private const string Personal = "Personal";
    private const string Business = "Business";

    private static DocumentTypeDefinition T(
        DocumentType type, string name, string category, (string, int)[] keywords, params string[] expectedKeys) =>
        new(type, name, category, keywords, expectedKeys);

    public static readonly IReadOnlyList<DocumentTypeDefinition> All =
    [
        // ---------- Personal ----------
        T(DocumentType.Passport, "Passport", Personal,
            [("passport", 4), ("جواز سفر", 4), ("republic of", 1), ("place of birth", 1)],
            "passportNumber", "surname", "givenNames", "nationality", "dateOfBirth", "sex", "placeOfBirth", "issueDate", "expiryDate", "placeOfIssue"),

        T(DocumentType.EmiratesId, "Emirates ID", Personal,
            [("resident identity card", 5), ("identity card", 4), ("emirates id", 4), ("بطاقة هوية", 5), ("بطاقة الهوية", 5),
             ("united arab emirates", 2), ("federal authority for identity", 3), ("id number", 2)],
            "emiratesIdNumber", "fullName", "nationality", "dateOfBirth", "sex", "issueDate", "expiryDate"),

        T(DocumentType.IdCard, "ID card (other country)", Personal,
            [("identity card", 2), ("national id", 3)],
            "cardNumber", "fullName", "nationality", "dateOfBirth", "expiryDate"),

        T(DocumentType.ResidenceVisa, "Residence visa / entry permit", Personal,
            [("residence visa", 5), ("entry permit", 5), ("residence permit", 5), ("إقامة", 4), ("تأشيرة", 3), ("uid", 2), ("sponsor", 2), ("visa", 2)],
            "visaNumber", "fullName", "uidNumber", "passportNumber", "occupation", "sponsorName", "issueDate", "expiryDate"),

        T(DocumentType.DrivingLicense, "Driving licence", Personal,
            [("driving license", 5), ("driving licence", 5), ("driver license", 5), ("رخصة قيادة", 5), ("permitted vehicles", 3), ("traffic code", 2)],
            "licenseNumber", "fullName", "nationality", "dateOfBirth", "issueDate", "expiryDate", "placeOfIssue", "trafficCodeNumber"),

        T(DocumentType.VehicleRegistration, "Vehicle registration (Mulkiya)", Personal,
            [("vehicle license", 5), ("vehicle licence", 5), ("vehicle registration", 5), ("mulkiya", 5), ("ملكية مركبة", 5), ("رخصة مركبة", 5),
             ("chassis", 3), ("engine no", 2), ("plate", 2), ("insurance", 1)],
            "plateNumber", "ownerName", "trafficCodeNumber", "chassisNumber", "vehicleMake", "vehicleModel", "modelYear", "registrationDate", "expiryDate", "insuranceCompany"),

        T(DocumentType.SalaryCertificate, "Salary certificate", Personal,
            [("salary certificate", 6), ("to whom it may concern", 3), ("basic salary", 3), ("gross salary", 2), ("employed with", 2), ("date of joining", 2), ("شهادة راتب", 5)],
            "fullName", "employer", "occupation", "joiningDate", "basicSalary", "totalSalary"),

        T(DocumentType.LabourContract, "Employment / labour contract", Personal,
            [("employment contract", 5), ("labour contract", 5), ("labor contract", 5), ("عقد عمل", 5), ("mohre", 3), ("work permit", 2), ("probation", 2)],
            "fullName", "employer", "occupation", "contractStartDate", "basicSalary", "totalSalary", "contractType"),

        T(DocumentType.TenancyContract, "Tenancy contract (Ejari)", Personal,
            [("tenancy contract", 6), ("lease agreement", 5), ("ejari", 4), ("عقد إيجار", 5), ("landlord", 2), ("tenant", 2), ("annual rent", 3), ("security deposit", 2)],
            "landlordName", "tenantName", "propertyType", "plotNumber", "premisesNumber", "contractStartDate", "contractEndDate", "annualRent", "securityDeposit"),

        T(DocumentType.UtilityBill, "Utility / telecom bill", Personal,
            [("dewa", 4), ("sewa", 4), ("addc", 4), ("aadc", 4), ("fewa", 4), ("etisalat", 3), ("electricity", 2), ("water", 1), ("kwh", 3),
             ("premise", 2), ("consumption", 2), ("bill", 1)],
            "accountNumber", "premisesNumber", "invoiceNumber", "invoiceDate", "dueDate", "period", "totalAmount"),

        T(DocumentType.BankStatement, "Bank statement", Personal,
            [("statement of account", 6), ("account statement", 6), ("bank statement", 6), ("كشف حساب", 5), ("opening balance", 3), ("closing balance", 3), ("iban", 1), ("debit", 1), ("credit", 1)],
            "bankName", "accountHolderName", "accountNumber", "iban", "period", "openingBalance", "closingBalance"),

        // ---------- Business ----------
        T(DocumentType.TradeLicense, "Trade / commercial licence", Business,
            [("trade license", 6), ("trade licence", 6), ("commercial license", 6), ("commercial licence", 6), ("رخصة تجارية", 6),
             ("department of economy", 3), ("economic development", 3), ("free zone", 2), ("legal form", 3), ("licensed activities", 3), ("activities", 1)],
            "licenseNumber", "companyName", "tradeName", "legalForm", "activities", "issueDate", "expiryDate", "issuingAuthority"),

        T(DocumentType.VatCertificate, "VAT registration certificate", Business,
            [("tax registration certificate", 6), ("certificate of registration", 4), ("value added tax", 3), ("federal tax authority", 4),
             ("effective registration date", 4), ("شهادة تسجيل", 4)],
            "trn", "companyName", "address", "effectiveRegistrationDate"),

        T(DocumentType.TaxInvoice, "Tax invoice", Business,
            [("tax invoice", 7), ("فاتورة ضريبية", 7), ("trn", 2), ("vat", 2)],
            "invoiceNumber", "invoiceDate", "supplierName", "supplierTrn", "customerName", "subtotal", "vatAmount", "totalAmount"),

        T(DocumentType.Invoice, "Invoice", Business,
            [("invoice", 4), ("proforma", 3), ("فاتورة", 4), ("bill to", 2), ("due date", 1)],
            "invoiceNumber", "invoiceDate", "supplierName", "customerName", "totalAmount"),

        T(DocumentType.CreditNote, "Credit note", Business,
            [("credit note", 7), ("tax credit note", 8), ("إشعار دائن", 7)],
            "creditNoteNumber", "invoiceNumber", "issueDate", "supplierName", "customerName", "vatAmount", "totalAmount"),

        T(DocumentType.Receipt, "Receipt", Business,
            [("receipt", 5), ("إيصال", 5), ("cashier", 2), ("change", 1), ("thank you", 2), ("card", 1), ("cash", 1), ("payment received", 3)],
            "receiptNumber", "supplierName", "transactionDate", "totalAmount", "paymentMethod"),

        T(DocumentType.Quotation, "Quotation", Business,
            [("quotation", 6), ("عرض سعر", 6), ("quote", 3), ("validity", 2), ("valid until", 1)],
            "quotationNumber", "issueDate", "supplierName", "customerName", "totalAmount"),

        T(DocumentType.PurchaseOrder, "Purchase order / LPO", Business,
            [("purchase order", 7), ("local purchase order", 7), ("أمر شراء", 7), ("lpo", 3)],
            "purchaseOrderNumber", "issueDate", "supplierName", "customerName", "totalAmount"),

        T(DocumentType.DeliveryNote, "Delivery note", Business,
            [("delivery note", 7), ("delivery order", 6), ("إذن تسليم", 7), ("received by", 2), ("received in good condition", 3)],
            "deliveryNoteNumber", "issueDate", "supplierName", "customerName", "purchaseOrderNumber"),
    ];

    public static readonly IReadOnlyDictionary<DocumentType, DocumentTypeDefinition> ByType =
        All.ToDictionary(t => t.Type);

    /// <summary>Invoice-like documents: their TRNs are split into supplierTrn / customerTrn.</summary>
    public static readonly IReadOnlySet<DocumentType> InvoiceLike = new HashSet<DocumentType>
    {
        DocumentType.TaxInvoice, DocumentType.Invoice, DocumentType.CreditNote, DocumentType.Receipt,
        DocumentType.Quotation, DocumentType.PurchaseOrder, DocumentType.DeliveryNote, DocumentType.UtilityBill
    };
}
