// noinspection ExceptionCaughtLocallyJS
const deleteSubplatformButton = document.getElementById('deleteSubPlatform') as HTMLButtonElement;
if (deleteSubplatformButton) {
    deleteSubplatformButton.addEventListener('click', function(event) {
        if (!confirm("Weet u zeker dat u dit Subplatform, en alles wat hieraan is gekoppeld, wilt verwijderen?")) {
            event.preventDefault();
        }
    });
}
async function getSubPlatformName(subPlatformId: number, rowId: string): Promise<void> {
    try {
        const response = await fetch(`/Api/Subplatforms/${subPlatformId}`);
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        const subPlatform = await response.json();
        const tdElement = document.getElementById(`subplatform-cell-${rowId}`) as HTMLTableCellElement;
        tdElement.textContent = subPlatform.name;
    } catch (error) {
        console.error('Failed to fetch subplatform data:', error);
    }
}

document.addEventListener('DOMContentLoaded', async () => {
    const rows = document.querySelectorAll('tr[data-manager-id]');
    const promises = Array.from(rows).map(row => {
        const subPlatformId = parseInt(row.getAttribute('data-manager-id')!, 10);
        const rowId = row.getAttribute('id')!;
        return getSubPlatformName(subPlatformId, rowId);
    });

    await Promise.all(promises);
});