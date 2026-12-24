document.addEventListener("DOMContentLoaded", function () {

    const slides = document.querySelectorAll(".hero-slide");
    const dots = document.querySelectorAll(".hero-dot");

    const nextBtn = document.querySelector(".hero-next");
    const prevBtn = document.querySelector(".hero-prev");

    // Stop if carousel does not exist
    if (!slides.length || !nextBtn || !prevBtn) {
        return;
    }

    let currentSlide = 0;
    let slideInterval;


    // Display selected slide
    function showSlide(index) {

        slides[currentSlide].classList.remove("active");
        dots[currentSlide]?.classList.remove("active");

        currentSlide = (index + slides.length) % slides.length;

        slides[currentSlide].classList.add("active");
        dots[currentSlide]?.classList.add("active");
    }


    // Next Slide
    function nextSlide() {
        showSlide(currentSlide + 1);
    }


    // Previous Slide
    function previousSlide() {
        showSlide(currentSlide - 1);
    }


    // Automatic Sliding
    function startSlider() {

        clearInterval(slideInterval);

        slideInterval = setInterval(function () {
            nextSlide();
        }, 5000);
    }


    // Next Button Click
    nextBtn.addEventListener("click", function () {
        nextSlide();
        startSlider();
    });


    // Previous Button Click
    prevBtn.addEventListener("click", function () {
        previousSlide();
        startSlider();
    });


    // Indicator Click
    dots.forEach(function (dot, index) {

        dot.addEventListener("click", function () {

            showSlide(index);
            startSlider();

        });

    });


    // Start Carousel
    startSlider();

});