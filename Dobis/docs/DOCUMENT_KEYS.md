# DoBis OCR: Document key list

The standard keys the API returns in `data.fields`, for UAE personal and business documents.
The same list is served live by `GET /api/catalog`. This file is generated from it.

## How it works

- Every document returns the **same key names**, whatever wording the document uses. For example, "Inv No", "Invoice #" and "رقم الفاتورة" all become `invoiceNumber`.
- Only keys that were found are returned. `missingFields` lists the keys the detected document type normally has but that were not found.
- Labels that are not in this list still come back, in `additionalFields` (e.g. `"cashier": "Maria"`).
- Some keys are found **without a label**, by their pattern: TRN (15 digits starting with 100), Emirates ID number (784-…), IBAN (AE…), UAE phone numbers, email, website, VAT rate and currency.

### Value formats

| Kind | Format | Example |
|---|---|---|
| Date | `yyyy-MM-dd`, read day-first as in the UAE | `14/12/2026` becomes `2026-12-14` |
| Amount | Plain number, 2 decimals, no currency or commas | `AED 13,125.00` becomes `13125.00` |
| Percent | Plain number | `5%` becomes `5` |
| Identifier | As printed, trimmed | `INV-2026-1187` |
| Text | Trimmed; the Arabic half of a bilingual value is dropped | `Al Noor Trading LLC` |
| TRN | 15 digits | `100234567800003` |
| Emirates ID | `784-YYYY-NNNNNNN-N` | `784-1980-1234567-1` |
| IBAN | No spaces | `AE070331234567890123456` |
| Phone | International | `+97141234567` |
| Checks | `"true"` / `"false"` | `isExpired`, `amountsVerified` |

## Document types (21)

| documentType | Name | Category | Keys it normally has |
|---|---|---|---|
| `Passport` | Passport | Personal | `passportNumber`, `surname`, `givenNames`, `nationality`, `dateOfBirth`, `sex`, `placeOfBirth`, `issueDate`, `expiryDate`, `placeOfIssue` |
| `EmiratesId` | Emirates ID | Personal | `emiratesIdNumber`, `fullName`, `nationality`, `dateOfBirth`, `sex`, `issueDate`, `expiryDate` |
| `IdCard` | ID card (other country) | Personal | `cardNumber`, `fullName`, `nationality`, `dateOfBirth`, `expiryDate` |
| `ResidenceVisa` | Residence visa / entry permit | Personal | `visaNumber`, `fullName`, `uidNumber`, `passportNumber`, `occupation`, `sponsorName`, `issueDate`, `expiryDate` |
| `DrivingLicense` | Driving licence | Personal | `licenseNumber`, `fullName`, `nationality`, `dateOfBirth`, `issueDate`, `expiryDate`, `placeOfIssue`, `trafficCodeNumber` |
| `VehicleRegistration` | Vehicle registration (Mulkiya) | Personal | `plateNumber`, `ownerName`, `trafficCodeNumber`, `chassisNumber`, `vehicleMake`, `vehicleModel`, `modelYear`, `registrationDate`, `expiryDate`, `insuranceCompany` |
| `SalaryCertificate` | Salary certificate | Personal | `fullName`, `employer`, `occupation`, `joiningDate`, `basicSalary`, `totalSalary` |
| `LabourContract` | Employment / labour contract | Personal | `fullName`, `employer`, `occupation`, `contractStartDate`, `basicSalary`, `totalSalary`, `contractType` |
| `TenancyContract` | Tenancy contract (Ejari) | Personal | `landlordName`, `tenantName`, `propertyType`, `plotNumber`, `premisesNumber`, `contractStartDate`, `contractEndDate`, `annualRent`, `securityDeposit` |
| `UtilityBill` | Utility / telecom bill | Personal | `accountNumber`, `premisesNumber`, `invoiceNumber`, `invoiceDate`, `dueDate`, `period`, `totalAmount` |
| `BankStatement` | Bank statement | Personal | `bankName`, `accountHolderName`, `accountNumber`, `iban`, `period`, `openingBalance`, `closingBalance` |
| `TradeLicense` | Trade / commercial licence | Business | `licenseNumber`, `companyName`, `tradeName`, `legalForm`, `activities`, `issueDate`, `expiryDate`, `issuingAuthority` |
| `VatCertificate` | VAT registration certificate | Business | `trn`, `companyName`, `address`, `effectiveRegistrationDate` |
| `TaxInvoice` | Tax invoice | Business | `invoiceNumber`, `invoiceDate`, `supplierName`, `supplierTrn`, `customerName`, `subtotal`, `vatAmount`, `totalAmount` |
| `Invoice` | Invoice | Business | `invoiceNumber`, `invoiceDate`, `supplierName`, `customerName`, `totalAmount` |
| `CreditNote` | Credit note | Business | `creditNoteNumber`, `invoiceNumber`, `issueDate`, `supplierName`, `customerName`, `vatAmount`, `totalAmount` |
| `Receipt` | Receipt | Business | `receiptNumber`, `supplierName`, `transactionDate`, `totalAmount`, `paymentMethod` |
| `Quotation` | Quotation | Business | `quotationNumber`, `issueDate`, `supplierName`, `customerName`, `totalAmount` |
| `PurchaseOrder` | Purchase order / LPO | Business | `purchaseOrderNumber`, `issueDate`, `supplierName`, `customerName`, `totalAmount` |
| `DeliveryNote` | Delivery note | Business | `deliveryNoteNumber`, `issueDate`, `supplierName`, `customerName`, `purchaseOrderNumber` |
| `Generic` | Any other document | n/a | Labelled values only |

## All keys (123)

### Document

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `documentNumber` | Identifier | Generic document / serial number | document no, document number, doc no, serial no, serial number |
| `referenceNumber` | Identifier | Reference number | reference, reference no, reference number, ref, ref no, your ref, our ref, المرجع, رقم المرجع |
| `issueDate` | Date | Date the document was issued | issue date, date of issue, issued on, issuing date, issued date, تاريخ الإصدار, تاريخ الاصدار |
| `expiryDate` | Date | Date the document expires | expiry date, date of expiry, expiry, expires on, expiration date, exp date, valid until, valid till, valid upto, تاريخ الانتهاء, تاريخ الإنتهاء |
| `placeOfIssue` | Text | Place / emirate where issued | place of issue, issuing place, issued at, issue place, مكان الإصدار, مكان الاصدار |
| `issuingAuthority` | Text | Authority that issued the document | issuing authority, issued by, authority, جهة الإصدار |
| `date` | Date | Unlabelled 'Date'. Renamed to the document's main date (invoiceDate, transactionDate or issueDate) | date, dated, التاريخ |

### Person

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `fullName` | Text | Full name of the person | name, full name, holder name, holder's name, card holder, cardholder name, employee name, name of employee, الاسم, الإسم |
| `surname` | Text | Surname / family name | surname, sumame, last name, family name, اسم العائلة |
| `givenNames` | Text | Given / first names | given names, given name, given name(s), first name, forename |
| `fatherName` | Text | Father's / legal guardian's name | name of father, name of father/legal guardian, father's name, father name, اسم الأب |
| `motherName` | Text | Mother's name | name of mother, mother's name, mother name, اسم الأم |
| `spouseName` | Text | Spouse's name | name of spouse, spouse's name, spouse name, اسم الزوج, اسم الزوجة |
| `nationality` | Text | Nationality | nationality, الجنسية |
| `dateOfBirth` | Date | Date of birth | date of birth, dob, birth date, d.o.b, تاريخ الميلاد |
| `placeOfBirth` | Text | Place of birth | place of birth, birth place, مكان الميلاد |
| `sex` | Text | Sex / gender (M, F) | sex, gender, الجنس |

### Identity & visa

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `passportNumber` | Identifier | Passport number | passport no, passport number, passport #, رقم الجواز, رقم جواز السفر |
| `emiratesIdNumber` | Identifier | Emirates ID number (784-YYYY-NNNNNNN-N) | id number, id no, emirates id, emirates id no, emirates id number, eid no, identity number, identity no, رقم الهوية |
| `cardNumber` | Identifier | Card number (e.g. Emirates ID card number) | card number, card no, رقم البطاقة |
| `personalNumber` | Identifier | Personal number from the passport MRZ | *(set by the API / MRZ)* |
| `issuingCountry` | Text | Issuing country (ISO code) | issuing country, country code, issuing state, country of issue |
| `visaNumber` | Identifier | Visa / entry permit number | visa no, visa number, entry permit no, entry permit number, permit no, رقم التأشيرة |
| `visaType` | Text | Visa type | visa type, type of visa, نوع التأشيرة |
| `uidNumber` | Identifier | Unified ID (UID) number | uid, uid no, u.i.d, u.i.d no, unified number, الرقم الموحد |
| `fileNumber` | Identifier | Residence file number | file no, file number, residence no, رقم الملف |
| `sponsorName` | Text | Sponsor name | sponsor, sponsor name, الكفيل, اسم الكفيل |
| `occupation` | Text | Occupation / profession / designation | occupation, profession, designation, job title, position, المهنة |
| `employer` | Text | Employer name | employer, employer name, جهة العمل, صاحب العمل |

### Driving & vehicle

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `licenseNumber` | Identifier | Licence number (driving or trade licence) | license no, licence no, license number, licence number, lic no, license #, رقم الرخصة |
| `trafficCodeNumber` | Identifier | Traffic code / traffic file number | traffic code, traffic code no, t.c. no, tc no, traffic file no, traffic file number, رمز المرور, رقم الملف المروري |
| `licenseCategories` | Text | Permitted vehicle categories on a driving licence | permitted vehicles, license class, licence class, vehicle class, categories, category |
| `plateNumber` | Identifier | Vehicle plate number | plate no, plate number, plate, رقم اللوحة |
| `ownerName` | Text | Registered owner | owner, owner name, owner's name, المالك, اسم المالك |
| `chassisNumber` | Identifier | Chassis number / VIN | chassis no, chassis number, chassis, vin, vin no, رقم الشاصي, رقم الهيكل |
| `engineNumber` | Identifier | Engine number | engine no, engine number, رقم المحرك |
| `vehicleMake` | Text | Vehicle make / manufacturer | make, vehicle make, manufacturer, الصنع |
| `vehicleModel` | Text | Vehicle model | model, vehicle model, الطراز |
| `modelYear` | Identifier | Model year / year of manufacture | model year, year of manufacture, year of make, سنة الصنع |
| `vehicleColor` | Text | Vehicle colour | color, colour, vehicle color, اللون |
| `vehicleType` | Text | Vehicle type / body type | vehicle type, veh type, body type, نوع المركبة |
| `registrationDate` | Date | Vehicle registration date | registration date, reg date, reg. date, date of registration, تاريخ التسجيل |
| `insuranceCompany` | Text | Insurance company | insurance company, insurer, insurance, شركة التأمين |
| `insurancePolicyNumber` | Identifier | Insurance policy number | policy no, policy number, insurance policy no, رقم الوثيقة |
| `insuranceExpiryDate` | Date | Insurance expiry date | insurance expiry, insurance exp, policy expiry, insurance expiry date |

### Company

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `companyName` | Text | Legal / company name | company name, company, legal name, name of company, establishment name, business name, اسم الشركة, اسم المنشأة |
| `tradeName` | Text | Trade name | trade name, الاسم التجاري |
| `legalForm` | Text | Legal form (LLC, sole establishment, FZE, ...) | legal form, legal type, legal status, company type, الشكل القانوني |
| `activities` | Text | Licensed business activities | activities, activity, business activity, licensed activities, النشاط, الأنشطة |
| `registrationNumber` | Identifier | Commercial registration number | registration no, registration number, cr no, commercial register no, commercial registration no, register no, رقم السجل التجاري |
| `chamberNumber` | Identifier | Chamber of commerce membership number | chamber no, chamber of commerce no, membership no, dcci no, رقم العضوية |
| `managerName` | Text | Manager name | manager, manager name, general manager, المدير |
| `partners` | Text | Owners / partners / shareholders | partners, owners, shareholders, الشركاء |
| `trn` | Identifier | Tax Registration Number (15 digits). On invoices it becomes supplierTrn / customerTrn | trn, trn no, trn number, tax registration number, tax registration no, vat registration number, vat registration no, vat reg no, vat no, الرقم الضريبي, رقم التسجيل الضريبي |
| `effectiveRegistrationDate` | Date | VAT effective registration date | effective registration date, effective date, تاريخ التسجيل الفعلي |

### Invoice & receipt

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `invoiceNumber` | Identifier | Invoice / bill number | invoice no, invoice number, invoice #, inv no, inv #, tax invoice no, tax invoice number, bill no, bill number, رقم الفاتورة |
| `invoiceDate` | Date | Invoice / bill date | invoice date, date of invoice, bill date, date of supply, supply date, تاريخ الفاتورة |
| `dueDate` | Date | Payment due date | due date, payment due, payment due date, due on, pay by, تاريخ الاستحقاق |
| `supplierName` | Text | Supplier / seller / merchant | supplier, supplier name, seller, vendor, vendor name, merchant, merchant name, store, المورد, البائع |
| `supplierTrn` | Identifier | Supplier TRN | supplier trn, seller trn, vendor trn, supplier vat no |
| `customerName` | Text | Customer / buyer | customer, customer name, bill to, billed to, buyer, client, client name, sold to, invoice to, العميل, المشتري |
| `customerTrn` | Identifier | Customer TRN | customer trn, buyer trn, client trn, recipient trn, customer vat no |
| `purchaseOrderNumber` | Identifier | Purchase order / LPO number | po no, po number, p.o. no, p.o no, purchase order no, purchase order number, lpo no, lpo number, lpo, رقم أمر الشراء |
| `quotationNumber` | Identifier | Quotation number | quotation no, quotation number, quote no, quote number, رقم عرض السعر |
| `deliveryNoteNumber` | Identifier | Delivery note / delivery order number | delivery note no, delivery note number, delivery order no, do no, dn no |
| `creditNoteNumber` | Identifier | Credit note number | credit note no, credit note number, cn no |
| `receiptNumber` | Identifier | Receipt number | receipt no, receipt number, receipt #, رقم الإيصال |
| `transactionId` | Identifier | Transaction / reference id on a payment | transaction id, transaction no, transaction number, txn id, txn no, trans id, trx no, rrn, رقم العملية |
| `transactionDate` | Date | Transaction date | transaction date, txn date, date & time, date/time, date time, تاريخ العملية |

### Amounts & VAT

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `currency` | Text | Currency (AED unless stated otherwise) | currency, العملة |
| `subtotal` | Amount | Total before VAT | subtotal, sub total, sub-total, total before vat, total excl vat, total excl. vat, total excluding vat, amount excluding vat, taxable amount, total taxable amount, net amount, المجموع الفرعي |
| `discountAmount` | Amount | Discount | discount, discount amount, الخصم |
| `vatRate` | Percent | VAT rate in percent (usually 5) | vat rate, vat %, tax rate, نسبة الضريبة |
| `vatAmount` | Amount | VAT amount | vat, vat amount, total vat, vat 5%, vat @ 5%, 5% vat, vat (5%), tax amount, output vat, ضريبة القيمة المضافة, مبلغ الضريبة |
| `totalAmount` | Amount | Total including VAT (grand total) | total, total amount, grand total, total due, amount due, net total, total payable, invoice total, total incl vat, total incl. vat, total including vat, total inclusive of vat, total (aed), total aed, الإجمالي, المجموع, المبلغ الإجمالي |
| `amountPaid` | Amount | Amount paid / tendered | amount paid, paid amount, paid, cash, tendered, المبلغ المدفوع |
| `balanceDue` | Amount | Balance still to pay | balance due, balance, outstanding, outstanding amount, الرصيد المستحق |

### Payment & bank

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `paymentMethod` | Text | Payment method (cash, card, transfer, cheque) | payment method, payment mode, mode of payment, paid by, payment type, طريقة الدفع |
| `paymentTerms` | Text | Payment terms (e.g. 30 days) | payment terms, terms of payment, credit terms, terms, شروط الدفع |
| `bankName` | Text | Bank name | bank, bank name, اسم البنك |
| `accountNumber` | Identifier | Bank / utility account number | account no, account number, a/c no, acct no, contract account, رقم الحساب |
| `iban` | Identifier | IBAN (AE + 21 digits) | iban, iban no, رقم الآيبان, الآيبان |
| `swiftCode` | Identifier | SWIFT / BIC code | swift, swift code, bic, swift/bic |
| `accountHolderName` | Text | Account holder name | account name, account holder, account title, اسم صاحب الحساب |
| `period` | Text | Statement or billing period | period, statement period, billing period, bill period, الفترة |
| `openingBalance` | Amount | Opening balance | opening balance, balance brought forward, الرصيد الافتتاحي |
| `closingBalance` | Amount | Closing balance | closing balance, balance carried forward, available balance, الرصيد الختامي |

### Employment

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `employeeId` | Identifier | Employee / staff number | employee id, employee no, employee number, staff id, staff no, emp no, emp id, الرقم الوظيفي |
| `joiningDate` | Date | Date of joining | date of joining, joining date, join date, employed since, تاريخ الالتحاق |
| `basicSalary` | Amount | Basic salary | basic salary, basic, الراتب الأساسي |
| `housingAllowance` | Amount | Housing allowance | housing allowance, accommodation allowance, housing, بدل السكن |
| `transportAllowance` | Amount | Transport allowance | transport allowance, transportation allowance, transport, بدل المواصلات |
| `otherAllowances` | Amount | Other allowances | other allowances, other allowance, allowances, بدلات أخرى |
| `totalSalary` | Amount | Total / gross monthly salary | total salary, gross salary, total monthly salary, monthly salary, net salary, total package, إجمالي الراتب |
| `workPermitNumber` | Identifier | Work permit / labour card number | work permit no, work permit number, labour card no, labor card no, labour card number, رقم تصريح العمل |
| `contractType` | Text | Contract type | contract type, type of contract, نوع العقد |

### Property & tenancy

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `contractNumber` | Identifier | Contract number | contract no, contract number, رقم العقد |
| `ejariNumber` | Identifier | Ejari registration number | ejari no, ejari number, ejari, رقم إيجاري |
| `landlordName` | Text | Landlord / lessor | landlord, landlord name, lessor, lessor name, المؤجر |
| `tenantName` | Text | Tenant / lessee | tenant, tenant name, lessee, lessee name, المستأجر |
| `propertyType` | Text | Property type (apartment, villa, office, ...) | property type, unit type, type of property, نوع العقار |
| `plotNumber` | Identifier | Plot / land number | plot no, plot number, land no, land number, رقم الأرض |
| `makaniNumber` | Identifier | Makani number | makani no, makani number, makani, رقم مكاني |
| `premisesNumber` | Identifier | DEWA / utility premises number | premises no, premise no, premises number, premise number, dewa premises no, رقم المبنى, رقم العقار |
| `buildingName` | Text | Building name | building name, building, اسم المبنى |
| `unitNumber` | Identifier | Unit / flat / villa number | unit no, unit number, flat no, apartment no, property no, villa no, رقم الوحدة |
| `location` | Text | Area / community | location, area, community, district, المنطقة |
| `contractStartDate` | Date | Contract start date | contract start date, contract start, start date, commencement date, period from, تاريخ البداية |
| `contractEndDate` | Date | Contract end date | contract end date, contract end, end date, period to, تاريخ النهاية |
| `annualRent` | Amount | Annual rent | annual rent, yearly rent, rent amount, rent, الإيجار السنوي |
| `contractValue` | Amount | Total contract value | contract value, total contract value, قيمة العقد |
| `securityDeposit` | Amount | Security deposit | security deposit, security deposit amount, deposit, مبلغ التأمين |
| `numberOfCheques` | Identifier | Number of cheques / payments | no of cheques, no. of cheques, number of cheques, cheques, عدد الشيكات |

### Utility

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `previousBalance` | Amount | Previous balance / arrears on a bill | previous balance, arrears, الرصيد السابق |
| `consumption` | Text | Consumption (kWh, gallons, ...) | consumption, units consumed, total consumption, الاستهلاك |

### Contact

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `address` | Text | Address | address, registered address, العنوان |
| `postalCode` | Identifier | Postal / PIN / ZIP code | pin, pin code, pincode, postal code, post code, zip, zip code |
| `poBox` | Identifier | P.O. Box | p.o. box, po box, p o box, p.o.box, ص.ب, ص ب |
| `phoneNumber` | Identifier | Phone / mobile number (normalised to +971...) | phone, phone no, tel, tel no, telephone, mobile, mobile no, mob, contact no, الهاتف, الجوال |
| `email` | Identifier | Email address | email, e-mail, email id, البريد الإلكتروني |
| `website` | Identifier | Website | website, web, الموقع الإلكتروني |

### Checks

| Key | Kind | Meaning | Labels it is read from |
|---|---|---|---|
| `isExpired` | Computed | "true" if expiryDate is in the past | *(set by the API / MRZ)* |
| `amountsVerified` | Computed | "true" if subtotal - discount + VAT = total (only when all are found) | *(set by the API / MRZ)* |

## Notes

- Arabic labels are matched only if the OCR engine reads Arabic. The default models are English (`PaddleOcr:Model = EnglishV5`, `Tesseract:Language = eng`). Use `ArabicV5` / `eng+ara` for Arabic documents.
- On invoices, receipts and other invoice-like documents, a plain `TRN` becomes `supplierTrn`, or `customerTrn` when it appears near "Bill To / Customer / Buyer". On other documents it stays `trn`.
- An unlabelled `Date` becomes `invoiceDate` (invoices, bills), `transactionDate` (receipts) or `issueDate` (everything else).
- `totalAmount` takes the largest labelled total on the page.
- Field definitions live in `src/DoBis.OCR.Application/Catalog/FieldCatalog.cs` and document types in `DocumentTypeCatalog.cs`. Add a label there to support new wording.
