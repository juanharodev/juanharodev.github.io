const localApiPort = "localhost:5086";
const apiURL = `http://${localApiPort}/weather`


function temperatureToEmoji(temperature){
    if(typeof(temperature) != "number"){
        return "Not a number"
    }
    if(temperature < 5){
        return "🥶"
    }
    if(temperature < 20){
        return "😃"
    }
    if(temperature < 30){
        return "😎"
    }
    return "🥵"
}

document.addEventListener('DOMContentLoaded', async ()=>{
    const responseDisplay = document.querySelector("#weather");
    const weatherForm = document.querySelector("#weather-search");

    weatherForm.addEventListener("submit", async (e)=>{
        e.preventDefault();
        const city = document.querySelector("#city-name").value.toLowerCase();
        try{
            responseDisplay.innerHTML = "Searching...";
            const response = await fetch(apiURL + `/${city}`);
            if(!response.ok){
                throw new Error("HTTP status " + response.status);
            }
            const json = await response.json();
            responseDisplay.innerHTML = 
            `
                Location: ${json.location}
                Date: ${json.date}
                Temperature: ${json.temperature}
                Summary: ${temperatureToEmoji(json.temperature)}
            `
        }
        catch(e){
            responseDisplay.innerHTML = `
                Error: ${e.message}
            `
        }
    });

});