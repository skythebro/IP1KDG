window.onload = function() {
    if (window.location.pathname.includes('GuideNotes') || window.location.pathname.includes('GuideEditNotes')) {
        var select = document.getElementsByClassName('longDropdown')[0];
        for (var i = 0; i < select.options.length; i++) {
            var option = select.options[i];
            if (option.text.length > 50) {
                option.text = option.text.substring(0, 50) + '...';
            }
        }
    }
}