
using System.Text.Json;

namespace Congruent.HmacGenerator.Services;

public sealed class RequestPayloadValidator
{
    private static readonly HashSet<string> CompanyFields =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "action",
            "locationNumber",
            "name",
            "taxEIN",
            "fidelityDivisionNumber",
            "legalName",
            "address1",
            "address2",
            "country",
            "stateId",
            "city",
            "postalCode",
            "sponsorPostalCode",
            "email",
            "phoneNumber",
            "website",
            "SICCode",
            "businessCode",
            "businessType",
            "taxedAs",
            "operatesAs",
            "stateOfIncorporation",
            "companyStartDate",
            "fisicalYearMonth",
            "fisicalYearDay",
            "employerPaysFee",
            "eligibleForLoan",
            "billingLocationNumber",
            "payrollProvider",
            "faxNumber",
            "recordKeeperId",
            "effectiveDate",
            "planDetails"
        };

    private static readonly HashSet<string> ContactFields =
        new(StringComparer.OrdinalIgnoreCase)
        {
            "action",
            "planContactId",
            "firstName",
            "middleName",
            "lastName",
            "workEmail",
            "personalEmail",
            "primaryContactNumber",
            "secondaryContactNumber",
            "contactType",
            "planType",
            "status",
            "locationNumber",
            "addressLine1",
            "addressLine2",
            "addressLine3",
            "city",
            "countryId",
            "stateId",
            "foreignState",
            "foreignCountry",
            "zipcode"
        };

    public void Validate(string path, string body)
    {
        if (string.IsNullOrWhiteSpace(body))
            throw new ArgumentException("Request body is required.");

        JsonDocument document;

        try
        {
            document = JsonDocument.Parse(body);
        }
        catch (JsonException)
        {
            throw new ArgumentException("Request body must contain valid JSON.");
        }

        using (document)
        {
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object)
                throw new ArgumentException("Request body must be a JSON object.");

            bool isCompany = path.Equals(
                "/api/v1/Company/CompanySync",
                StringComparison.OrdinalIgnoreCase);

            bool isContact = path.Equals(
                "/api/v1/Contact/SaveContact",
                StringComparison.OrdinalIgnoreCase);

            if (!isCompany && !isContact)
                throw new ArgumentException("Unsupported API endpoint.");

            var allowedFields = isCompany ? CompanyFields : ContactFields;

            foreach (var property in root.EnumerateObject())
            {
                if (!allowedFields.Contains(property.Name))
                {
                    throw new ArgumentException(
                        $"Field '{property.Name}' is not valid for {(isCompany ? "Company Sync" : "Save Contact")}.");
                }
            }

            // Validate Company Sync planDetails when supplied.
            if (isCompany &&
                TryGetPropertyIgnoreCase(root, "planDetails", out var plans))
            {
                if (plans.ValueKind != JsonValueKind.Array)
                    throw new ArgumentException("planDetails must be an array.");

                foreach (var plan in plans.EnumerateArray())
                {
                    if (plan.ValueKind != JsonValueKind.Object)
                        throw new ArgumentException("Each planDetails item must be a JSON object.");

                    foreach (var property in plan.EnumerateObject())
                    {
                        if (!property.Name.Equals("planType", StringComparison.OrdinalIgnoreCase))
                        {
                            throw new ArgumentException(
                                $"Field '{property.Name}' is not valid inside planDetails.");
                        }
                    }
                }
            }
        }
    }

    private static bool TryGetPropertyIgnoreCase(
        JsonElement element,
        string propertyName,
        out JsonElement value)
    {
        foreach (var property in element.EnumerateObject())
        {
            if (property.Name.Equals(propertyName, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }

        value = default;
        return false;
    }
}
