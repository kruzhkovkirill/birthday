// Автозакрытие уведомлений через 5 секунд
document.querySelectorAll('.toast-banner').forEach(function (banner) {
    setTimeout(function () {
        banner.style.transition = 'opacity 0.3s';
        banner.style.opacity = '0';
        setTimeout(function () { banner.remove(); }, 300);
    }, 5000);
});
