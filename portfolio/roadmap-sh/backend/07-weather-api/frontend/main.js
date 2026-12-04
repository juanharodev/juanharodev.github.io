const localApiPort = "localhost:5086";
const apiURL = `http://${localApiPort}/weather`


function temperatureToEmoji(temperature){
    console.log(typeof(temperature));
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
    
    try{
        const response = await fetch(apiURL);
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