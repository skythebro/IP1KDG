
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
    

    function confirmDelete() {
        return confirm("Are you sure you want to delete this subtheme?");
    }
    if (window.location.pathname === '/Subtheme') {
        const searchInput = document.getElementById('searchInput');
        if (searchInput) {
            searchInput.addEventListener('input', searchFlows);
        } else {
            console.error('searchInput not found');
        }
        
}
interface Theme {
    id: number;
    name: string;
}
async function fetchThemes(): Promise<Theme[]> {
    const response = await fetch('/api/themes');
    if (!response.ok) {
        throw new Error('Failed to fetch themes');
    }
    return await response.json();
}

async function populateThemesSelect(): Promise<void> {
    try {
        const themes = await fetchThemes();
        const selectElement = document.getElementById('theme') as HTMLSelectElement;
        selectElement.required = true;
        selectElement.innerHTML = '';
        const defaultOption = new Option('Select a theme', '');
        defaultOption.disabled = true;
        defaultOption.selected = true;
        selectElement.appendChild(defaultOption);
        themes.forEach(theme => {
            selectElement.appendChild(new Option(theme.name, theme.id.toString()));
        });
    } catch (error) {
        console.error('Error fetching themes:', error);
    }
}

window.addEventListener('DOMContentLoaded', () => {
    populateThemesSelect();
});
