// Define a function to handle the search functionality
function searchFlows() {
    // Get the search input element
    const searchInput = document.getElementById('searchInput');

    if (!searchInput) {
        console.error('searchInput not found');
        return;
    }

    // Get all rows of the table
    const rows = document.querySelectorAll('table tbody tr');

    // Convert the NodeList to an array for easier manipulation
    const rowsArray = Array.from(rows);

    // Get the search query
    const searchQuery = (searchInput as HTMLInputElement).value.toLowerCase();

    // Loop through each row
    rowsArray.forEach(row => {
        // Get the flow name cell content
        const cell = row.querySelector('td:nth-child(1)');
        if (!cell) {
            console.error('Cell not found');
            return;
        }

        const flowName = cell.textContent?.toLowerCase() || '';

        // Check if the flow name contains the search query
        if (flowName.includes(searchQuery)) {
            // If it matches, display the row
            (row as HTMLElement).style.display = '';
        } else {
            // If it doesn't match, hide the row
            (row as HTMLElement).style.display = 'none';
        }
    });
}

// Add event listener to the search button
const searchButton = document.getElementById('searchButton');
if (searchButton) {
    searchButton.addEventListener('click', searchFlows);
} else {
    console.error('searchButton not found');
}

// Add event listener to the search input for real-time filtering
const searchInput = document.getElementById('searchInput');
if (searchInput) {
    searchInput.addEventListener('input', searchFlows);
} else {
    console.error('searchInput not found');
}