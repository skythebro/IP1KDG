// Select the button
const emailButton: HTMLAnchorElement = document.getElementById('emailButton') as HTMLAnchorElement;

// Get the user's email and the sub-theme ID from data attributes on the button
const subThemeId: string = emailButton?.getAttribute('data-subthemeid') as string;

// Check if the userEmail is available
if (emailButton) {
    // Make a fetch request to your server to check if the user's email is already linked
    fetch(`/Api/UserFlows/IsEmailLinked?subThemeId=${subThemeId}`)
        .then(response => response.json())
        .then(data => {
            if (data) {
                // If the email is already linked, disable the button and change its text
                if (emailButton) {
                    emailButton.textContent = 'Already linked';
                    emailButton.classList.add('disabled');
                }
            }
        })
        .catch(error => console.error('Error:', error));
}
