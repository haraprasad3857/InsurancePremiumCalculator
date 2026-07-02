async function calculatePremium() {

    const age = parseInt(document.getElementById("age").value);
    const deathCover = parseFloat(document.getElementById("deathCover").value);
    const occupation = document.getElementById("occupation").value;

    if (!age || !deathCover || occupation === "") {
        document.getElementById("premium").value = "";
        return;
    }

    const response = await fetch("/api/PremiumApi/calculate", {
        method: "POST",
        headers: {
            "Content-Type": "application/json"
        },
        body: JSON.stringify({
            age: age,
            deathCover: deathCover,
            occupation: occupation
        })
    });

    if (response.ok) {

        const result = await response.json();

        document.getElementById("premium").value =
            result.premium.toFixed(2);
    }
}

document.getElementById("occupation")
    .addEventListener("change", calculatePremium);

document.getElementById("age")
    .addEventListener("input", calculatePremium);

document.getElementById("deathCover")
    .addEventListener("input", calculatePremium);