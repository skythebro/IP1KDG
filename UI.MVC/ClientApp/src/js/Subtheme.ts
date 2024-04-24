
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
function confirmDelete() {
    return confirm("Are you sure you want to delete this subtheme?");
}

// Get all themes
interface Theme {
    id: number;
    name: string;
}
// Fetch themes asynchronously
async function fetchThemes(): Promise<Theme[]> {
    // Simulate fetching themes from an external data source
    // Replace this with your actual code to fetch themes
    const response = await fetch('/api/themes'); // Assuming an API endpoint to fetch themes
    if (!response.ok) {
        throw new Error('Failed to fetch themes');
    }
    return await response.json();
}

// Populate the <select> element with themes
async function populateThemesSelect(): Promise<void> {
    try {
        const themes = await fetchThemes();
        const selectElement = document.getElementById('theme') as HTMLSelectElement;
        selectElement.required = true;
        // Clear existing options
        selectElement.innerHTML = '';
        // Add an empty option
        const defaultOption = new Option('Select a theme', '');
        defaultOption.disabled = true;
        defaultOption.selected = true;
        selectElement.appendChild(defaultOption);
        // Add options for each theme
        themes.forEach(theme => {
            selectElement.appendChild(new Option(theme.name, theme.id.toString()));
        });
    } catch (error) {
        console.error('Error fetching themes:', error);
    }
}

// Call populateThemesSelect() when the page loads or when needed
window.addEventListener('DOMContentLoaded', () => {
    populateThemesSelect();
});
