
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

function deleteSubtheme(subthemeId: string) {
    const confirmDelete = confirm('Are you sure you want to delete this subtheme?');

    if (confirmDelete) {
        fetch(`/api/subtheme/${subthemeId}`, {
            method: 'DELETE'
        })
            .then(response => {
                if (response.ok) {
                    window.location.reload();
                } else {
                    alert('Failed to delete subtheme');
                }
            })
            .catch(error => {
                console.error('Failed to delete subtheme', error);
                alert('Failed to delete subtheme');
            });
    }
}
function editSubtheme(subthemeId: string) {
    window.location.href = `/Subtheme/Edit/${subthemeId}`;
}

const createSubthemeButton = document.getElementById('createSubthemeButton');


createSubthemeButton?.addEventListener('click', () => {

    window.location.href = '/Subtheme/Create';
});