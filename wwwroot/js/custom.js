document.addEventListener('DOMContentLoaded', function () {
    const themeToggleBtn = document.getElementById('themeToggleBtn');
    const themeIcon = document.getElementById('themeIcon');
    const themeText = document.getElementById('themeText');

    function applyTheme(isDark) {
        if (isDark) {
            document.body.classList.add('dark-mode');
            if (themeIcon) themeIcon.className = 'bi bi-sun-fill me-1';
            if (themeText) themeText.textContent = 'Light Mode';
        } else {
            document.body.classList.remove('dark-mode');
            if (themeIcon) themeIcon.className = 'bi bi-moon-fill me-1';
            if (themeText) themeText.textContent = 'Dark Mode';
        }
    }

    // 1. قراءة الوضع عند التحميل
    const savedTheme = localStorage.getItem('theme');
    applyTheme(savedTheme === 'dark');

    // 2. ربط زر التبديل
    if (themeToggleBtn) {
        themeToggleBtn.addEventListener('click', function () {
            const isCurrentlyDark = document.body.classList.contains('dark-mode');
            const newTheme = !isCurrentlyDark;
            
            localStorage.setItem('theme', newTheme ? 'dark' : 'light');
            applyTheme(newTheme);
        });
    }
});