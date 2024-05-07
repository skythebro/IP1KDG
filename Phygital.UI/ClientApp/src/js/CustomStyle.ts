interface UserPreferences {
    backgroundColor: string;
    font: string;
}

async function fetchUserPreferences(subplatformId: number): Promise<UserPreferences> {
    try {
        const response = await fetch(`/api/Styles/${subplatformId}`);
        if (!response.ok) {
            throw new Error('Failed to fetch user preferences');
        }
        return await response.json();
    } catch (error) {
        console.error('Error fetching user preferences:', error);
        return { backgroundColor: '#ff0000', font: 'Roboto, sans-serif' };
    }
}

function updateUserStyles(): void {
    const subplatformId = 2;
    fetchUserPreferences(subplatformId)
        .then((userPreferences: UserPreferences) => {
            document.documentElement.style.setProperty('--background-color', userPreferences.backgroundColor);
            document.documentElement.style.setProperty('--font-family', userPreferences.font);
        })
        .catch((error: Error) => {
            console.error('Error updating user styles:', error);
        });
}

window.addEventListener('DOMContentLoaded', updateUserStyles);