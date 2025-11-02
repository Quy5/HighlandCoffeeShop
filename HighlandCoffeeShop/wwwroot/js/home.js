// JS tạo chữ cong và responsive
(function () {
    const title = document.querySelector('.story-title');
    if (!title) return;

    // Các tham số bạn có thể chỉnh:
    const config = {
        // bán kính (px) -- càng lớn thì vòng cung càng phẳng
        baseRadius: 150,
        // góc tổng (deg) -- càng lớn thì vòng cung càng cong
        baseTotalAngle: 50,
        // khi màn hình nhỏ, scale xuống (tối ưu hiển thị)
        smallScreenScale: 0.7,
        smallScreenWidth: 600
    };

    // Lưu nội dung gốc (để render lại khi resize)
    const originalText = title.textContent.trim();

    function renderArc() {
        // Xóa nội dung cũ
        title.innerHTML = '';

        // điều chỉnh theo kích thước màn hình
        const width = title.clientWidth || title.parentElement.clientWidth;
        let radius = config.baseRadius;
        let totalAngle = config.baseTotalAngle;

        if (window.innerWidth <= config.smallScreenWidth) {
            radius *= config.smallScreenScale;
            totalAngle *= 1.05; // để trên mobile hơi cong hơn một chút
        } else {
            // giản đơn: nếu container quá nhỏ so với text, tăng góc để tránh chồng chữ
            const approxCharWidth = parseFloat(getComputedStyle(title).fontSize) * 0.55;
            const approxTextWidth = approxCharWidth * originalText.length;
            if (approxTextWidth > width) {
                // tăng góc khi chữ dài hơn vùng
                totalAngle = Math.min(90, totalAngle + (approxTextWidth - width) / 8);
            }
        }

        // Các ký tự (giữ dấu cách)
        const chars = Array.from(originalText);
        const n = chars.length;

        // Nếu chỉ 1 ký tự thì đặt ở giữa
        if (n === 1) {
            const span = document.createElement('span');
            span.className = 'char';
            span.textContent = chars[0];
            title.appendChild(span);
            return;
        }

        // góc bước giữa hai ký tự
        const step = totalAngle / Math.max(1, n - 1);
        // bắt đầu từ -totalAngle/2 để cân giữa hai bên (tạo cung hướng lên)
        const start = -totalAngle / 2;

        chars.forEach((ch, i) => {
            const span = document.createElement('span');
            span.className = 'char';
            // xử lý khoảng trắng: dùng &nbsp; để giữ độ rộng
            if (ch === ' ') {
                span.innerHTML = '&nbsp;';
                span.style.padding = '0 6px'; // tăng khoảng cách cho space
            } else {
                span.textContent = ch;
            }

            const angle = start + step * i; // góc (deg)
            // transform: rotate(angle) translateY(-radius) rotate(-angle)
            // -> đặt ký tự lên vòng cung nhưng giữ chữ thẳng
            span.style.transform = `rotate(${angle}deg) translateY(-${radius}px) rotate(${-angle}deg)`;
            title.appendChild(span);
        });
    }

    // lần đầu render
    renderArc();

    // rerender khi đổi kích thước màn hình (throttle nhẹ)
    let resizeTimer = null;
    window.addEventListener('resize', () => {
        if (resizeTimer) clearTimeout(resizeTimer);
        resizeTimer = setTimeout(() => {
            renderArc();
        }, 80);
    });
})();

window.addEventListener("scroll", () => {
    const scrollY = window.scrollY;

    document.querySelectorAll(".small-img").forEach((img, i) => {
        // mỗi ảnh di chuyển khác nhau nhẹ một chút
        const speed = 0.6 + i * 0.4; // ảnh 1, 2, 3 lệch nhẹ
        const offset = scrollY * speed * 0.05; // nhân nhỏ để mượt
        img.style.transform = `translateY(${offset}px)`;
    });
});




const carousel = document.querySelector('.carousel-track');
const prevBtn = document.querySelector('.carousel-btn.prev');
const nextBtn = document.querySelector('.carousel-btn.next');

let isDown = false;
let startX;
let scrollLeft;

// Kéo chuột
carousel.addEventListener('mousedown', (e) => {
    isDown = true;
    carousel.classList.add('active');
    startX = e.pageX - carousel.offsetLeft;
    scrollLeft = carousel.scrollLeft;
});
carousel.addEventListener('mouseleave', () => { isDown = false; carousel.classList.remove('active'); });
carousel.addEventListener('mouseup', () => { isDown = false; carousel.classList.remove('active'); });
carousel.addEventListener('mousemove', (e) => {
    if (!isDown) return;
    e.preventDefault();
    const x = e.pageX - carousel.offsetLeft;
    const walk = (x - startX) * 2; // tốc độ scroll
    carousel.scrollLeft = scrollLeft - walk;
});

// Click nút điều hướng
nextBtn.addEventListener('click', () => {
    carousel.scrollBy({ left: 240, behavior: 'smooth' });
});
prevBtn.addEventListener('click', () => {
    carousel.scrollBy({ left: -240, behavior: 'smooth' });
});
