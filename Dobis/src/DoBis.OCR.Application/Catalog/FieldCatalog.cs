namespace DoBis.OCR.Application.Catalog;

/// <summary>
/// The standard key list for UAE personal and business documents.
/// Every key the API can return in "fields" is defined here, with the labels
/// (English + Arabic) it may appear under on a document. A label belongs to one key only.
/// </summary>
public static class FieldCatalog
{
    public const string Document = "Document";
    public const string Person = "Person";
    public const string Identity = "Identity & visa";
    public const string Vehicle = "Driving & vehicle";
    public const string Company = "Company";
    public const string Invoice = "Invoice & receipt";
    public const string Amounts = "Amounts & VAT";
    public const string Bank = "Payment & bank";
    public const string Employment = "Employment";
    public const string Property = "Property & tenancy";
    public const string Utility = "Utility";
    public const string Contact = "Contact";
    public const string Checks = "Checks";

    private static FieldDefinition F(string key, string group, FieldKind kind, string description, params string[] labels) =>
        new(key, group, kind, description, labels);

    public static readonly IReadOnlyList<FieldDefinition> All =
    [
        // ---------- Document ----------
        F("documentNumber", Document, FieldKind.Identifier, "Generic document / serial number",
            "document no", "document number", "doc no", "serial no", "serial number"),
        F("referenceNumber", Document, FieldKind.Identifier, "Reference number",
            "reference", "reference no", "reference number", "ref", "ref no", "your ref", "our ref", "المرجع", "رقم المرجع"),
        F("issueDate", Document, FieldKind.Date, "Date the document was issued",
            "issue date", "date of issue", "issued on", "issuing date", "issued date", "تاريخ الإصدار", "تاريخ الاصدار"),
        F("expiryDate", Document, FieldKind.Date, "Date the document expires",
            "expiry date", "date of expiry", "expiry", "expires on", "expiration date", "exp date", "valid until", "valid till", "valid upto", "تاريخ الانتهاء", "تاريخ الإنتهاء"),
        F("placeOfIssue", Document, FieldKind.Text, "Place / emirate where issued",
            "place of issue", "issuing place", "issued at", "issue place", "مكان الإصدار", "مكان الاصدار"),
        F("issuingAuthority", Document, FieldKind.Text, "Authority that issued the document",
            "issuing authority", "issued by", "authority", "جهة الإصدار"),
        F("date", Document, FieldKind.Date, "Unlabelled 'Date'. Renamed to the document's main date (invoiceDate, transactionDate or issueDate)",
            "date", "dated", "التاريخ"),

        // ---------- Person ----------
        F("fullName", Person, FieldKind.Text, "Full name of the person",
            "name", "full name", "holder name", "holder's name", "card holder", "cardholder name", "employee name", "name of employee", "الاسم", "الإسم"),
        F("surname", Person, FieldKind.Text, "Surname / family name",
            "surname", "sumame", "last name", "family name", "اسم العائلة"), // "sumame": common OCR misread of "surname"
        F("givenNames", Person, FieldKind.Text, "Given / first names",
            "given names", "given name", "given name(s)", "first name", "forename"),
        F("fatherName", Person, FieldKind.Text, "Father's / legal guardian's name",
            "name of father", "name of father/legal guardian", "father's name", "father name", "اسم الأب"),
        F("motherName", Person, FieldKind.Text, "Mother's name",
            "name of mother", "mother's name", "mother name", "اسم الأم"),
        F("spouseName", Person, FieldKind.Text, "Spouse's name",
            "name of spouse", "spouse's name", "spouse name", "اسم الزوج", "اسم الزوجة"),
        F("nationality", Person, FieldKind.Text, "Nationality",
            "nationality", "الجنسية"),
        F("dateOfBirth", Person, FieldKind.Date, "Date of birth",
            "date of birth", "dob", "birth date", "d.o.b", "تاريخ الميلاد"),
        F("placeOfBirth", Person, FieldKind.Text, "Place of birth",
            "place of birth", "birth place", "مكان الميلاد"),
        F("sex", Person, FieldKind.Text, "Sex / gender (M, F)",
            "sex", "gender", "الجنس"),

        // ---------- Identity & visa ----------
        F("passportNumber", Identity, FieldKind.Identifier, "Passport number",
            "passport no", "passport number", "passport #", "رقم الجواز", "رقم جواز السفر"),
        F("emiratesIdNumber", Identity, FieldKind.Identifier, "Emirates ID number (784-YYYY-NNNNNNN-N)",
            "id number", "id no", "emirates id", "emirates id no", "emirates id number", "eid no", "identity number", "identity no", "رقم الهوية"),
        F("cardNumber", Identity, FieldKind.Identifier, "Card number (e.g. Emirates ID card number)",
            "card number", "card no", "رقم البطاقة"),
        F("personalNumber", Identity, FieldKind.Identifier, "Personal number from the passport MRZ"),
        F("issuingCountry", Identity, FieldKind.Text, "Issuing country (ISO code)",
            "issuing country", "country code", "issuing state", "country of issue"),
        F("visaNumber", Identity, FieldKind.Identifier, "Visa / entry permit number",
            "visa no", "visa number", "entry permit no", "entry permit number", "permit no", "رقم التأشيرة"),
        F("visaType", Identity, FieldKind.Text, "Visa type",
            "visa type", "type of visa", "نوع التأشيرة"),
        F("uidNumber", Identity, FieldKind.Identifier, "Unified ID (UID) number",
            "uid", "uid no", "u.i.d", "u.i.d no", "unified number", "الرقم الموحد"),
        F("fileNumber", Identity, FieldKind.Identifier, "Residence file number",
            "file no", "file number", "residence no", "رقم الملف"),
        F("sponsorName", Identity, FieldKind.Text, "Sponsor name",
            "sponsor", "sponsor name", "الكفيل", "اسم الكفيل"),
        F("occupation", Identity, FieldKind.Text, "Occupation / profession / designation",
            "occupation", "profession", "designation", "job title", "position", "المهنة"),
        F("employer", Identity, FieldKind.Text, "Employer name",
            "employer", "employer name", "جهة العمل", "صاحب العمل"),

        // ---------- Driving & vehicle ----------
        F("licenseNumber", Vehicle, FieldKind.Identifier, "Licence number (driving or trade licence)",
            "license no", "licence no", "license number", "licence number", "lic no", "license #", "رقم الرخصة"),
        F("trafficCodeNumber", Vehicle, FieldKind.Identifier, "Traffic code / traffic file number",
            "traffic code", "traffic code no", "t.c. no", "tc no", "traffic file no", "traffic file number", "رمز المرور", "رقم الملف المروري"),
        F("licenseCategories", Vehicle, FieldKind.Text, "Permitted vehicle categories on a driving licence",
            "permitted vehicles", "license class", "licence class", "vehicle class", "categories", "category"),
        F("plateNumber", Vehicle, FieldKind.Identifier, "Vehicle plate number",
            "plate no", "plate number", "plate", "رقم اللوحة"),
        F("ownerName", Vehicle, FieldKind.Text, "Registered owner",
            "owner", "owner name", "owner's name", "المالك", "اسم المالك"),
        F("chassisNumber", Vehicle, FieldKind.Identifier, "Chassis number / VIN",
            "chassis no", "chassis number", "chassis", "vin", "vin no", "رقم الشاصي", "رقم الهيكل"),
        F("engineNumber", Vehicle, FieldKind.Identifier, "Engine number",
            "engine no", "engine number", "رقم المحرك"),
        F("vehicleMake", Vehicle, FieldKind.Text, "Vehicle make / manufacturer",
            "make", "vehicle make", "manufacturer", "الصنع"),
        F("vehicleModel", Vehicle, FieldKind.Text, "Vehicle model",
            "model", "vehicle model", "الطراز"),
        F("modelYear", Vehicle, FieldKind.Identifier, "Model year / year of manufacture",
            "model year", "year of manufacture", "year of make", "سنة الصنع"),
        F("vehicleColor", Vehicle, FieldKind.Text, "Vehicle colour",
            "color", "colour", "vehicle color", "اللون"),
        F("vehicleType", Vehicle, FieldKind.Text, "Vehicle type / body type",
            "vehicle type", "veh type", "body type", "نوع المركبة"),
        F("registrationDate", Vehicle, FieldKind.Date, "Vehicle registration date",
            "registration date", "reg date", "reg. date", "date of registration", "تاريخ التسجيل"),
        F("insuranceCompany", Vehicle, FieldKind.Text, "Insurance company",
            "insurance company", "insurer", "insurance", "شركة التأمين"),
        F("insurancePolicyNumber", Vehicle, FieldKind.Identifier, "Insurance policy number",
            "policy no", "policy number", "insurance policy no", "رقم الوثيقة"),
        F("insuranceExpiryDate", Vehicle, FieldKind.Date, "Insurance expiry date",
            "insurance expiry", "insurance exp", "policy expiry", "insurance expiry date"),

        // ---------- Company ----------
        F("companyName", Company, FieldKind.Text, "Legal / company name",
            "company name", "company", "legal name", "name of company", "establishment name", "business name", "اسم الشركة", "اسم المنشأة"),
        F("tradeName", Company, FieldKind.Text, "Trade name",
            "trade name", "الاسم التجاري"),
        F("legalForm", Company, FieldKind.Text, "Legal form (LLC, sole establishment, FZE, ...)",
            "legal form", "legal type", "legal status", "company type", "الشكل القانوني"),
        F("activities", Company, FieldKind.Text, "Licensed business activities",
            "activities", "activity", "business activity", "licensed activities", "النشاط", "الأنشطة"),
        F("registrationNumber", Company, FieldKind.Identifier, "Commercial registration number",
            "registration no", "registration number", "cr no", "commercial register no", "commercial registration no", "register no", "رقم السجل التجاري"),
        F("chamberNumber", Company, FieldKind.Identifier, "Chamber of commerce membership number",
            "chamber no", "chamber of commerce no", "membership no", "dcci no", "رقم العضوية"),
        F("managerName", Company, FieldKind.Text, "Manager name",
            "manager", "manager name", "general manager", "المدير"),
        F("partners", Company, FieldKind.Text, "Owners / partners / shareholders",
            "partners", "owners", "shareholders", "الشركاء"),
        F("trn", Company, FieldKind.Identifier, "Tax Registration Number (15 digits). On invoices it becomes supplierTrn / customerTrn",
            "trn", "trn no", "trn number", "tax registration number", "tax registration no", "vat registration number", "vat registration no", "vat reg no", "vat no", "الرقم الضريبي", "رقم التسجيل الضريبي"),
        F("effectiveRegistrationDate", Company, FieldKind.Date, "VAT effective registration date",
            "effective registration date", "effective date", "تاريخ التسجيل الفعلي"),

        // ---------- Invoice & receipt ----------
        F("invoiceNumber", Invoice, FieldKind.Identifier, "Invoice / bill number",
            "invoice no", "invoice number", "invoice #", "inv no", "inv #", "tax invoice no", "tax invoice number", "bill no", "bill number", "رقم الفاتورة"),
        F("invoiceDate", Invoice, FieldKind.Date, "Invoice / bill date",
            "invoice date", "date of invoice", "bill date", "date of supply", "supply date", "تاريخ الفاتورة"),
        F("dueDate", Invoice, FieldKind.Date, "Payment due date",
            "due date", "payment due", "payment due date", "due on", "pay by", "تاريخ الاستحقاق"),
        F("supplierName", Invoice, FieldKind.Text, "Supplier / seller / merchant",
            "supplier", "supplier name", "seller", "vendor", "vendor name", "merchant", "merchant name", "store", "المورد", "البائع"),
        F("supplierTrn", Invoice, FieldKind.Identifier, "Supplier TRN",
            "supplier trn", "seller trn", "vendor trn", "supplier vat no"),
        F("customerName", Invoice, FieldKind.Text, "Customer / buyer",
            "customer", "customer name", "bill to", "billed to", "buyer", "client", "client name", "sold to", "invoice to", "العميل", "المشتري"),
        F("customerTrn", Invoice, FieldKind.Identifier, "Customer TRN",
            "customer trn", "buyer trn", "client trn", "recipient trn", "customer vat no"),
        F("purchaseOrderNumber", Invoice, FieldKind.Identifier, "Purchase order / LPO number",
            "po no", "po number", "p.o. no", "p.o no", "purchase order no", "purchase order number", "lpo no", "lpo number", "lpo", "رقم أمر الشراء"),
        F("quotationNumber", Invoice, FieldKind.Identifier, "Quotation number",
            "quotation no", "quotation number", "quote no", "quote number", "رقم عرض السعر"),
        F("deliveryNoteNumber", Invoice, FieldKind.Identifier, "Delivery note / delivery order number",
            "delivery note no", "delivery note number", "delivery order no", "do no", "dn no"),
        F("creditNoteNumber", Invoice, FieldKind.Identifier, "Credit note number",
            "credit note no", "credit note number", "cn no"),
        F("receiptNumber", Invoice, FieldKind.Identifier, "Receipt number",
            "receipt no", "receipt number", "receipt #", "رقم الإيصال"),
        F("transactionId", Invoice, FieldKind.Identifier, "Transaction / reference id on a payment",
            "transaction id", "transaction no", "transaction number", "txn id", "txn no", "trans id", "trx no", "rrn", "رقم العملية"),
        F("transactionDate", Invoice, FieldKind.Date, "Transaction date",
            "transaction date", "txn date", "date & time", "date/time", "date time", "تاريخ العملية"),

        // ---------- Amounts & VAT ----------
        F("currency", Amounts, FieldKind.Text, "Currency (AED unless stated otherwise)",
            "currency", "العملة"),
        F("subtotal", Amounts, FieldKind.Amount, "Total before VAT",
            "subtotal", "sub total", "sub-total", "total before vat", "total excl vat", "total excl. vat", "total excluding vat", "amount excluding vat", "taxable amount", "total taxable amount", "net amount", "المجموع الفرعي"),
        F("discountAmount", Amounts, FieldKind.Amount, "Discount",
            "discount", "discount amount", "الخصم"),
        F("vatRate", Amounts, FieldKind.Percent, "VAT rate in percent (usually 5)",
            "vat rate", "vat %", "tax rate", "نسبة الضريبة"),
        F("vatAmount", Amounts, FieldKind.Amount, "VAT amount",
            "vat", "vat amount", "total vat", "vat 5%", "vat @ 5%", "5% vat", "vat (5%)", "tax amount", "output vat", "ضريبة القيمة المضافة", "مبلغ الضريبة"),
        F("totalAmount", Amounts, FieldKind.Amount, "Total including VAT (grand total)",
            "total", "total amount", "grand total", "total due", "amount due", "net total", "total payable", "invoice total", "total incl vat", "total incl. vat", "total including vat", "total inclusive of vat", "total (aed)", "total aed", "الإجمالي", "المجموع", "المبلغ الإجمالي"),
        F("amountPaid", Amounts, FieldKind.Amount, "Amount paid / tendered",
            "amount paid", "paid amount", "paid", "cash", "tendered", "المبلغ المدفوع"),
        F("balanceDue", Amounts, FieldKind.Amount, "Balance still to pay",
            "balance due", "balance", "outstanding", "outstanding amount", "الرصيد المستحق"),

        // ---------- Payment & bank ----------
        F("paymentMethod", Bank, FieldKind.Text, "Payment method (cash, card, transfer, cheque)",
            "payment method", "payment mode", "mode of payment", "paid by", "payment type", "طريقة الدفع"),
        F("paymentTerms", Bank, FieldKind.Text, "Payment terms (e.g. 30 days)",
            "payment terms", "terms of payment", "credit terms", "terms", "شروط الدفع"),
        F("bankName", Bank, FieldKind.Text, "Bank name",
            "bank", "bank name", "اسم البنك"),
        F("accountNumber", Bank, FieldKind.Identifier, "Bank / utility account number",
            "account no", "account number", "a/c no", "acct no", "contract account", "رقم الحساب"),
        F("iban", Bank, FieldKind.Identifier, "IBAN (AE + 21 digits)",
            "iban", "iban no", "رقم الآيبان", "الآيبان"),
        F("swiftCode", Bank, FieldKind.Identifier, "SWIFT / BIC code",
            "swift", "swift code", "bic", "swift/bic"),
        F("accountHolderName", Bank, FieldKind.Text, "Account holder name",
            "account name", "account holder", "account title", "اسم صاحب الحساب"),
        F("period", Bank, FieldKind.Text, "Statement or billing period",
            "period", "statement period", "billing period", "bill period", "الفترة"),
        F("openingBalance", Bank, FieldKind.Amount, "Opening balance",
            "opening balance", "balance brought forward", "الرصيد الافتتاحي"),
        F("closingBalance", Bank, FieldKind.Amount, "Closing balance",
            "closing balance", "balance carried forward", "available balance", "الرصيد الختامي"),

        // ---------- Employment ----------
        F("employeeId", Employment, FieldKind.Identifier, "Employee / staff number",
            "employee id", "employee no", "employee number", "staff id", "staff no", "emp no", "emp id", "الرقم الوظيفي"),
        F("joiningDate", Employment, FieldKind.Date, "Date of joining",
            "date of joining", "joining date", "join date", "employed since", "تاريخ الالتحاق"),
        F("basicSalary", Employment, FieldKind.Amount, "Basic salary",
            "basic salary", "basic", "الراتب الأساسي"),
        F("housingAllowance", Employment, FieldKind.Amount, "Housing allowance",
            "housing allowance", "accommodation allowance", "housing", "بدل السكن"),
        F("transportAllowance", Employment, FieldKind.Amount, "Transport allowance",
            "transport allowance", "transportation allowance", "transport", "بدل المواصلات"),
        F("otherAllowances", Employment, FieldKind.Amount, "Other allowances",
            "other allowances", "other allowance", "allowances", "بدلات أخرى"),
        F("totalSalary", Employment, FieldKind.Amount, "Total / gross monthly salary",
            "total salary", "gross salary", "total monthly salary", "monthly salary", "net salary", "total package", "إجمالي الراتب"),
        F("workPermitNumber", Employment, FieldKind.Identifier, "Work permit / labour card number",
            "work permit no", "work permit number", "labour card no", "labor card no", "labour card number", "رقم تصريح العمل"),
        F("contractType", Employment, FieldKind.Text, "Contract type",
            "contract type", "type of contract", "نوع العقد"),

        // ---------- Property & tenancy ----------
        F("contractNumber", Property, FieldKind.Identifier, "Contract number",
            "contract no", "contract number", "رقم العقد"),
        F("ejariNumber", Property, FieldKind.Identifier, "Ejari registration number",
            "ejari no", "ejari number", "ejari", "رقم إيجاري"),
        F("landlordName", Property, FieldKind.Text, "Landlord / lessor",
            "landlord", "landlord name", "lessor", "lessor name", "المؤجر"),
        F("tenantName", Property, FieldKind.Text, "Tenant / lessee",
            "tenant", "tenant name", "lessee", "lessee name", "المستأجر"),
        F("propertyType", Property, FieldKind.Text, "Property type (apartment, villa, office, ...)",
            "property type", "unit type", "type of property", "نوع العقار"),
        F("plotNumber", Property, FieldKind.Identifier, "Plot / land number",
            "plot no", "plot number", "land no", "land number", "رقم الأرض"),
        F("makaniNumber", Property, FieldKind.Identifier, "Makani number",
            "makani no", "makani number", "makani", "رقم مكاني"),
        F("premisesNumber", Property, FieldKind.Identifier, "DEWA / utility premises number",
            "premises no", "premise no", "premises number", "premise number", "dewa premises no", "رقم المبنى", "رقم العقار"),
        F("buildingName", Property, FieldKind.Text, "Building name",
            "building name", "building", "اسم المبنى"),
        F("unitNumber", Property, FieldKind.Identifier, "Unit / flat / villa number",
            "unit no", "unit number", "flat no", "apartment no", "property no", "villa no", "رقم الوحدة"),
        F("location", Property, FieldKind.Text, "Area / community",
            "location", "area", "community", "district", "المنطقة"),
        F("contractStartDate", Property, FieldKind.Date, "Contract start date",
            "contract start date", "contract start", "start date", "commencement date", "period from", "تاريخ البداية"),
        F("contractEndDate", Property, FieldKind.Date, "Contract end date",
            "contract end date", "contract end", "end date", "period to", "تاريخ النهاية"),
        F("annualRent", Property, FieldKind.Amount, "Annual rent",
            "annual rent", "yearly rent", "rent amount", "rent", "الإيجار السنوي"),
        F("contractValue", Property, FieldKind.Amount, "Total contract value",
            "contract value", "total contract value", "قيمة العقد"),
        F("securityDeposit", Property, FieldKind.Amount, "Security deposit",
            "security deposit", "security deposit amount", "deposit", "مبلغ التأمين"),
        F("numberOfCheques", Property, FieldKind.Identifier, "Number of cheques / payments",
            "no of cheques", "no. of cheques", "number of cheques", "cheques", "عدد الشيكات"),

        // ---------- Utility ----------
        F("previousBalance", Utility, FieldKind.Amount, "Previous balance / arrears on a bill",
            "previous balance", "arrears", "الرصيد السابق"),
        F("consumption", Utility, FieldKind.Text, "Consumption (kWh, gallons, ...)",
            "consumption", "units consumed", "total consumption", "الاستهلاك"),

        // ---------- Contact ----------
        F("address", Contact, FieldKind.Text, "Address",
            "address", "registered address", "العنوان"),
        F("postalCode", Contact, FieldKind.Identifier, "Postal / PIN / ZIP code",
            "pin", "pin code", "pincode", "postal code", "post code", "zip", "zip code"),
        F("poBox", Contact, FieldKind.Identifier, "P.O. Box",
            "p.o. box", "po box", "p o box", "p.o.box", "ص.ب", "ص ب"),
        F("phoneNumber", Contact, FieldKind.Identifier, "Phone / mobile number (normalised to +971...)",
            "phone", "phone no", "tel", "tel no", "telephone", "mobile", "mobile no", "mob", "contact no", "الهاتف", "الجوال"),
        F("email", Contact, FieldKind.Identifier, "Email address",
            "email", "e-mail", "email id", "البريد الإلكتروني"),
        F("website", Contact, FieldKind.Identifier, "Website",
            "website", "web", "الموقع الإلكتروني"),

        // ---------- Checks (set by the API) ----------
        F("isExpired", Checks, FieldKind.Computed, "\"true\" if expiryDate is in the past"),
        F("amountsVerified", Checks, FieldKind.Computed, "\"true\" if subtotal - discount + VAT = total (only when all are found)"),
    ];

    public static readonly IReadOnlyDictionary<string, FieldDefinition> ByKey =
        All.ToDictionary(f => f.Key);

    /// <summary>Catalog position of each key, used to return fields in a stable order.</summary>
    public static readonly IReadOnlyDictionary<string, int> Order =
        All.Select((f, i) => (f.Key, i)).ToDictionary(x => x.Key, x => x.i);
}
