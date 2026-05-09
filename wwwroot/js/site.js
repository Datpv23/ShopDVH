$(document).ready(function () {

    // ==========================================
    // 1. LOGIC GIỎ HÀNG (AJAX)
    // ==========================================
    $(document).on("click", ".btn-add-cart", function (e) {
        e.preventDefault();
        var productId = $(this).data("id");

        $.ajax({
            url: "/Cart/AddToCart",
            type: "POST",
            data: { id: productId },
            success: function (response) {
                if (response.success) {
                    $("#cart-badge").text(response.count);
                    alert("Đã thêm vào giỏ hàng!");
                } else if (response.message === "PleaseLogin") {
                    if (confirm("Vui lòng đăng nhập để mua hàng. Đến trang đăng nhập?")) {
                        window.location.href = "/Identity/Account/Login";
                    }
                }
            }
        });
    });

    // ==========================================
    // 2. LOGIC VIDEO SHORTS (AUTOPLAY & OBSERVER)
    // ==========================================
    const observerOptions = { threshold: 0.6 };
    const observer = new IntersectionObserver((entries) => {
        entries.forEach(entry => {
            const video = entry.target.querySelector('video');
            if (video) {
                if (entry.isIntersecting) {
                    video.muted = false;
                    video.play().catch(error => console.log("Autoplay blocked"));
                } else {
                    video.pause();
                }
            }
        });
    }, observerOptions);

    document.querySelectorAll('.short-item').forEach(item => {
        observer.observe(item);
    });

    // "Mở khóa" âm thanh khi người dùng tương tác lần đầu
    $(document).one('click scroll touchstart', function () {
        $('video').each(function () {
            this.muted = false;
            if ($(this).is(":visible")) {
                this.play().catch(e => { });
            }
        });
    });

    // ==========================================
    // 3. DOUBLE TAP TO LIKE & PLAY/PAUSE VIDEO
    // ==========================================
    let lastTap = 0;
    $(document).on('click', '.v-short', function (e) {
        let currentTime = new Date().getTime();
        let tapLength = currentTime - lastTap;

        if (tapLength < 300 && tapLength > 0) {
            let shortItem = $(this).closest('.short-item');
            let heartIcon = shortItem.find('.big-heart-animation');
            let btnLike = shortItem.find('.btn-like');

            heartIcon.addClass('animate-heart').one('animationend', function () {
                $(this).removeClass('animate-heart');
            });

            if (!btnLike.hasClass('active')) {
                btnLike.click();
            }
            e.preventDefault();
        } else {
            this.paused ? this.play() : this.pause();
        }
        lastTap = currentTime;
    });

    // Click nút tim ở Sidebar
    $(document).on('click', '.btn-like', function () {
        let btn = $(this);
        let videoId = btn.data('id');
        $.post('/Shorts/ToggleLike', { id: videoId }, function (res) {
            if (res.success) {
                btn.toggleClass('active');
                btn.find('i').css('color', btn.hasClass('active') ? '#ff2d55' : 'white');
                btn.siblings('.like-count').text(res.newLikes);
            }
        });
    });

    // ==========================================
    // 4. LOGIC BÌNH LUẬN (OFFCANVAS)
    // ==========================================
    let offcanvasElement = document.getElementById('commentOffcanvas');
    let commentOffcanvas = offcanvasElement ? new bootstrap.Offcanvas(offcanvasElement) : null;

    $(document).on('click', '.btn-comment', function () {
        let videoId = $(this).data('id');
        $('#currentVideoId').val(videoId);
        $('#commentList').html('<div class="text-center mt-4"><div class="spinner-border text-light"></div></div>');
        if (commentOffcanvas) commentOffcanvas.show();
        loadComments(videoId);
    });

    $('#btnSendComment').click(function () {
        let videoId = $('#currentVideoId').val();
        let content = $('#txtComment').val();
        if (content.trim() === "") return;
        $.post('/Shorts/PostComment', { videoId: videoId, content: content }, function (res) {
            if (res.success) {
                $('#txtComment').val('');
                loadComments(videoId);
            }
        });
    });

    function loadComments(videoId) {
        $.get('/Shorts/GetComments?videoId=' + videoId, function (data) {
            $('#commentCount').text(data.length);
            let html = data.length === 0 ? "<p class='text-center text-secondary mt-4'>Chưa có bình luận nào.</p>" : "";
            data.forEach(c => {
                html += `<div class="comment-item" style="border-bottom:1px solid #333; padding:8px 0;">
                            <strong style="color:var(--color-primary);">${c.userName}</strong>: 
                            <span style="color:#fff;">${c.content}</span>
                         </div>`;
            });
            $('#commentList').html(html);
        });
    }

});