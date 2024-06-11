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

        const flowName = cell.textContent?.toLowerCase() ?? '';

        if (flowName.includes(searchQuery)) {
            // If it matches, display the row
            (row as HTMLElement).style.display = '';
        } else {

            (row as HTMLElement).style.display = 'none';
        }
    });
}

document.addEventListener('DOMContentLoaded', () => {
    const currentUrl = window.location.href;
    if (currentUrl.includes('/Subtheme')) {
        const searchInput = document.getElementById('searchInput');
        if (searchInput) {
            searchInput.addEventListener('input', searchFlows);
        } else {
            console.error('searchInput not found');
        }
    }
    if (currentUrl.includes('/Themes') || currentUrl.includes('/Subtheme/CreateSubtheme')) {
        populateThemesSelect();
    }
});

const deleteSubthemeButton: HTMLAnchorElement = document.getElementById('deleteSubthemeButton') as HTMLAnchorElement;
if (deleteSubthemeButton) {
    deleteSubthemeButton.addEventListener('click', confirmDelete);
}

function confirmDelete() {
    return confirm("Ben je zeker dat je dit subthema wilt verwijderen?");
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
        const defaultOption = new Option('Selecteer een Thema', '');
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

function validateFile(input: HTMLInputElement) {
    if (!input.files || input.files.length === 0) {
        alert('Geen bestand geselcteerd. Selecteer een bestand.');
        return;
    }

    let file = input.files[0];
    let maxSize = 5 * 1024 * 1024; // 5MB
    let supportedTypes = ['image/jpeg', 'image/png', 'image/gif'];

    if (file.size > maxSize) {
        alert('De bestandsgrootte kan niet groter zijn dan 5MB.');
        input.value = ''; // Clear the input
        return;
    }

    if (!supportedTypes.includes(file.type)) {
        alert('Bestandstype niet toegestaan. Enkel jpg, png, en gif zijn toegestaan.');
        input.value = ''; // Clear the input
        return;
    }
}

window.validateFile = function (input: HTMLInputElement) {
    if (!input.files || input.files.length === 0) {
        alert('Geen bestand geselcteerd. Selecteer een bestand.');
        return;
    }

    let file = input.files[0];
    let maxSize = 5 * 1024 * 1024; // 5MB
    let supportedTypes = ['image/jpeg', 'image/png', 'image/gif'];

    if (file.size > maxSize) {
        alert('De bestandsgrootte kan niet groter zijn dan 5MB.');
        input.value = ''; // Clear the input
        return;
    }

    if (!supportedTypes.includes(file.type)) {
        alert('Bestandstype niet toegestaan. Enkel jpg, png, en gif zijn toegestaan.');
        input.value = ''; // Clear the input
        return;
    }
}

