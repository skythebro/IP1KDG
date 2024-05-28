interface UserPreferences {
    primaryColor: string;
    secondaryColor: string;
    font: string;
}

async function getSubplatformIdBySubtheme(subthemeId: number): Promise<number> {
    const response = await fetch(`/Api/Styles/SubplatformIdBySubtheme/${subthemeId}`);

    if (!response.ok) {
        throw new Error(`HTTP error! status: ${response.status}`);
    }

    return await response.json();
}

async function fetchUserPreferences(id: number): Promise<UserPreferences> {
    const response = await fetch(`/Api/Styles/${id}`);
    if (!response.ok) {
        throw new Error('Failed to fetch user preferences');
    }
    return await response.json();
}

function getContrastColor(hexColor: string) {
    let r = parseInt(hexColor.substring(1, 2), 16);
    let g = parseInt(hexColor.substring(3, 2), 16);
    let b = parseInt(hexColor.substring(5, 2), 16);

    let brightness = (r * 299 + g * 587 + b * 114) / 1000;
    
    return brightness > 155 ? '#000000' : '#FFFFFF';
}

function updateUserStyles(): void {
    const url = new URL(window.location.href);
    const id = url.searchParams.get('id');
    if (id) {
        const path = url.pathname;
        if (path.includes('AllSubThemes')) {
            fetchUserPreferences(Number(id))
                .then((userPreferences: UserPreferences) => {
                    let primaryColor = userPreferences.primaryColor;
                    let secondaryColor = userPreferences.secondaryColor;
                    let primaryTextColor = getContrastColor(primaryColor);
                    let secondaryTextColor = getContrastColor(secondaryColor);

                    document.documentElement.style.setProperty('--primary-color', primaryColor);
                    document.documentElement.style.setProperty('--text-color', primaryTextColor);
                    document.documentElement.style.setProperty('--secondary-color', secondaryColor);
                    document.documentElement.style.setProperty('--secondary-text-color', secondaryTextColor);
                    document.documentElement.style.setProperty('--font-family', userPreferences.font);
                })
                .catch((error: Error) => {
                    console.error('Error updating user styles:', error);
                });
        } else if (path.includes('SubTheme')) {
            getSubplatformIdBySubtheme(Number(id))
                .then((subplatformId: number) => {
                    fetchUserPreferences(subplatformId)
                        .then((userPreferences: UserPreferences) => {
                            let primaryColor = userPreferences.primaryColor;
                            let secondaryColor = userPreferences.secondaryColor;
                            let primaryTextColor = getContrastColor(primaryColor);
                            let secondaryTextColor = getContrastColor(secondaryColor);

                            document.documentElement.style.setProperty('--primary-color', primaryColor);
                            document.documentElement.style.setProperty('--secondary-color', secondaryColor);
                            document.documentElement.style.setProperty('--text-color', primaryTextColor);
                            document.documentElement.style.setProperty('--secondary-text-color', secondaryTextColor);
                            document.documentElement.style.setProperty('--font-family', userPreferences.font);
                        })
                        .catch((error: Error) => {
                            console.error('Error updating user styles:', error);
                        });
                })
                .catch((error: Error) => {
                    console.error('Error getting subplatform ID:', error);
                });
        }
    }
}
window.addEventListener('DOMContentLoaded', updateUserStyles);