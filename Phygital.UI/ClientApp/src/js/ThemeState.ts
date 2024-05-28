document.addEventListener('DOMContentLoaded', function() {
    const themeStateElements = document.querySelectorAll('.theme-state');
    const deleteThemeButton = document.getElementById('deleteThemeButton') as HTMLAnchorElement;

    if (deleteThemeButton) {
        deleteThemeButton.addEventListener('click', function(event) {
            if (!confirm("Ben je zeker dat je dit thema wilt verwijderen?")) {
                event.preventDefault();
            }
        });
    }
    themeStateElements.forEach((element) => {
        const inputElement = element as HTMLInputElement;
        inputElement.addEventListener('change', function() {
            const themeId: number = Number(inputElement.getAttribute('data-theme-id'));
            const newState: boolean = inputElement.checked; // Use the checked property instead of value

            const jsonData = JSON.stringify({
                id: themeId,
                state: newState
            });
            
            fetch('/Theme/UpdateState', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/json',
                },
                body: jsonData,
            })
                .then(response => {
                    if (!response.ok) {
                        throw new Error('Network response was not ok');
                    }
                    // Handle success
                })
                .catch(error => {
                    console.error('There has been a problem with your fetch operation:', error);
                    // Handle error
                });
        });
    });
});