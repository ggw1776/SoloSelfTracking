let pasteHandler = null;

export function attachPasteHandler(dotNetReference) {
    pasteHandler = async (event) => {
        if (event.target.closest?.("[data-allow-native-paste]")) {
            return;
        }

        event.preventDefault();

        const imageItem = Array.from(event.clipboardData?.items ?? [])
            .find(item =>
                item.kind === "file" &&
                item.type.startsWith("image/"));

        if (imageItem) {
            const file = imageItem.getAsFile();

            if (file) {
                const bytes = new Uint8Array(await file.arrayBuffer());

                await dotNetReference.invokeMethodAsync(
                    "HandlePastedImage",
                    bytes,
                    file.type
                );
            }

            return;
        }

        const pastedText = event.clipboardData?.getData("text/plain");

        if (pastedText)
            await processPastedText(dotNetReference, pastedText);
    };

    document.addEventListener("paste", pasteHandler);
}

async function processPastedText(dotNetReference, text) {
    const found = await dotNetReference.invokeMethodAsync(
        "HandlePastedItem",
        text
    );

    if (!found)
        toastr.error("item not found");
}

export function detachPasteHandler() {
    if (pasteHandler)
        document.removeEventListener("paste", pasteHandler);

    pasteHandler = null;
}