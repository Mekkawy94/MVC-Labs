window.addEventListener('DOMContentLoaded', () => {
    const nav = document.querySelector('#mainNav');
    function shrinkNav() {
        if (!nav) return;
        nav.classList.toggle('navbar-shrink', window.scrollY !== 0);
    }
    shrinkNav();
    document.addEventListener('scroll', shrinkNav);
    const mainNav = document.querySelector('#mainNav');
    if (mainNav && window.bootstrap) {
        new bootstrap.ScrollSpy(document.body, {
            target: '#mainNav',
            rootMargin: '0px 0px -40%'
        });
    }
    const toggler = document.querySelector('.navbar-toggler');
    const navLinks = Array.from(document.querySelectorAll('#navbarResponsive .nav-link'));
    navLinks.forEach(link => {
        link.addEventListener('click', () => {
            if (toggler && window.getComputedStyle(toggler).display !== 'none') {
                toggler.click();
            }
        });
    });
});
