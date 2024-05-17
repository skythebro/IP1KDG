async function getSubPlatformName(subPlatformId: number): Promise<void> {
    try {
        const response = await fetch(`/Api/Subplatforms/${subPlatformId}`);
        if (!response.ok) {
            throw new Error(`HTTP error! status: ${response.status}`);
        }
        const subPlatform = await response.json();
        const tdElement = document.getElementById(`subplatform-cell-${subPlatformId}`) as HTMLTableCellElement;
        tdElement.textContent = subPlatform.name;
    } catch (error) {
        console.error('Failed to fetch subplatform data:', error);
    }
}

document.addEventListener('DOMContentLoaded', async () => {
    const rows = document.querySelectorAll('tr[data-manager-id]');
    const promises = Array.from(rows).map(row => {
        const subPlatformId = parseInt(row.getAttribute('data-manager-id')!, 10);
        return getSubPlatformName(subPlatformId);
    });

    await Promise.all(promises);
});
