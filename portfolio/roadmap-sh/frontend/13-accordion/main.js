document.addEventListener('DOMContentLoaded',()=>{
    const accordions = document.querySelectorAll(".accordion");

    accordions.forEach((a)=>{
        let header = a.querySelector(".accordion-header");
        let content = a.querySelector(".accordion-content");
        let icon = a.querySelector(".accordion-icon");

        header.setAttribute('aria-expanded', content.classList.contains("active")? "true" : "false");
        
        header.addEventListener('click',()=>{
            content.classList.toggle("active")
            icon.classList.toggle("active")
            header.setAttribute('aria-expanded', content.classList.contains("active")? "true" : "false");
        });
    });
});