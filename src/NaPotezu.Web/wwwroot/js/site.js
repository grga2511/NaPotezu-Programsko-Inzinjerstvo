// Prikazivanje i skrivanje lozinke na obrascu.
const checkbox = document.getElementById("show-password");
const password = document.getElementById("password");

checkbox.addEventListener("change", function () {
    if (checkbox.checked) {
        password.type = "text";
    } else {
        password.type = "password";
    }
});
