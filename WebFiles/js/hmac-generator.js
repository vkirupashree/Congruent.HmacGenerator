
const swaggerUrls = {
    Local: "https://localhost:7270/integrationservice/api/swagger/index.html",
    Sandbox: "https://sandbox-cbs.coreretirementsolutions.com/integrationservice/api/swagger/index.html"
};

document.getElementById("swaggerEnvironment")
    .addEventListener("change", function () {
        document.getElementById("swaggerUrl").value =
            swaggerUrls[this.value];
    });

document.getElementById("openSwaggerButton")
    .addEventListener("click", function () {
        const swaggerUrl =
            document.getElementById("swaggerUrl").value.trim();

        if (!swaggerUrl) {
            alert("Please enter Swagger URL.");
            return;
        }

        try {
            const parsedUrl = new URL(swaggerUrl);

            if (parsedUrl.protocol !== "https:") {
                alert("Only HTTPS Swagger URLs are allowed.");
                return;
            }

            window.open(parsedUrl.href, "_blank", "noopener,noreferrer");
        } catch {
            alert("Please enter a valid Swagger URL.");
        }
    });

document.getElementById("generateButton")
    .addEventListener("click", async function () {

        const clientId = document.getElementById("clientId").value.trim();
        const path = document.getElementById("endpoint").value;
        const body = document.getElementById("requestBody").value;
        const bodyLineEnding =
            document.getElementById("bodyLineEnding").value;

        if (!clientId) {
            alert("Please enter Client ID.");
            return;
        }

        if (!body.trim()) {
            alert("Please enter the request body.");
            return;
        }

        try {
            // Normalize body according to the selected format.
            const normalizedBody = bodyLineEnding === "CRLF"
                ? body.replace(/\r\n/g, "\n").replace(/\n/g, "\r\n")
                : body.replace(/\r\n/g, "\n");

            // Convert the exact body bytes to Base64.
            const bodyBytes = new TextEncoder().encode(normalizedBody);

            let binary = "";
            for (const byte of bodyBytes) {
                binary += String.fromCharCode(byte);
            }

            const bodyBase64 = btoa(binary);

            console.log("Selected body format:", bodyLineEnding);
            console.log("Signing body bytes:", bodyBytes.length);

            // Send one signing request.
            const response = await fetch("/api/HmacGenerator/generate", {
                method: "POST",
                headers: {
                    "Content-Type": "application/json"
                },
                body: JSON.stringify({
                    clientId: clientId,
                    method: "POST",
                    path: path,
                    bodyBase64: bodyBase64
                })
            });

            const responseText = await response.text();

            let result = {};

            try {
                result = responseText ? JSON.parse(responseText) : {};
            } catch {
                result = { message: responseText };
            }

            if (!response.ok) {
                const serverMessage = result.message || responseText;

                if (serverMessage.includes("not valid for")) {
                    if (path === "/api/v1/Company/CompanySync") {
                        throw new Error("Invalid Company Sync payload.");
                    }

                    if (path === "/api/v1/Contact/SaveContact") {
                        throw new Error("Invalid Save Contact payload.");
                    }
                }

                throw new Error(serverMessage || "Unknown error.");
            }

            const headers = {
                "X-Client-Id": result.clientId,
                "X-Timestamp": result.timestamp,
                "X-Nonce": result.nonce,
                "X-Signature": result.signature,
                "Idempotency-Key": result.idempotencyKey,
                "X-Correlation-Id": result.correlationId
            };

            const headersList =
                document.getElementById("generatedHeadersList");

            headersList.innerHTML = "";

            Object.entries(headers).forEach(([key, value]) => {
                const item = document.createElement("div");
                item.className = "header-item";

                const top = document.createElement("div");
                top.className = "header-item-top";

                const name = document.createElement("span");
                name.className = "header-name";
                name.textContent = key;

                const copyButton = document.createElement("button");
                copyButton.type = "button";
                copyButton.className = "copy-header-button";
                copyButton.textContent = "Copy";

                copyButton.addEventListener("click", async () => {
                    try {
                        await navigator.clipboard.writeText(value);
                    } catch {
                        alert("Unable to copy header.");
                    }
                });

                const valueElement = document.createElement("div");
                valueElement.className = "header-value";
                valueElement.textContent = value;

                top.appendChild(name);
                top.appendChild(copyButton);

                item.appendChild(top);
                item.appendChild(valueElement);

                headersList.appendChild(item);
            });

            document.getElementById("canonicalRequest").value =
                result.canonicalRequest;

        } catch (error) {
            alert("HMAC generation failed: " + error.message);
        }
    });
