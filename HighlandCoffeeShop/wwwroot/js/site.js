// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
$(document).ready(function () {
    $('.add-to-cart').on('click', function (e) {
        e.preventDefault();
        var productId = $(this).data('id');
        $.post('/Cart/AddToCart', { productId: productId, quantity: 1 }, function (response) {
            alert('Đã thêm vào giỏ hàng!');
            // Có thể cập nhật số lượng giỏ mà không reload
        });
    });
});