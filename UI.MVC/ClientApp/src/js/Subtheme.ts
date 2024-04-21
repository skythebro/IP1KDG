
function searchFlows() {

    const searchInput = document.getElementById('searchInput');

    if (!searchInput) {
        console.error('searchInput not found');
        return;
    }


    const rows = document.querySelectorAll('table tbody tr');


    const rowsArray = Array.from(rows);


    const searchQuery = (searchInput as HTMLInputElement).value.toLowerCase();


    rowsArray.forEach(row => {

        const cell = row.querySelector('td:nth-child(1)');
        if (!cell) {
            console.error('Cell not found');
            return;
        }

        const flowName = cell.textContent?.toLowerCase() || '';
        
        if (flowName.includes(searchQuery)) {
            // If it matches, display the row
            (row as HTMLElement).style.display = '';
        } else {

            (row as HTMLElement).style.display = 'none';
        }
    });
}

// Add event listener to the search input for real-time filtering
const searchInput = document.getElementById('searchInput');
if (searchInput) {
    searchInput.addEventListener('input', searchFlows);
} else {
    console.error('searchInput not found');
}

export function confirmDelete(subthemeId: string) {
    const userConfirmation = confirm('Are you sure you want to delete this subtheme?');

    if (userConfirmation) {
        fetch('/Subtheme/DeleteSubtheme', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
            },
            body: JSON.stringify({ id: subthemeId }),
        })
            .then(response => response.json())
            .then(data => {
                location.reload();
            });
    }
}


