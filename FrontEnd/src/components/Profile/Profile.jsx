
// import App from './App.jsx'
import MainContent from "../MainContent/MainContent";

import { data } from "../MainContent/data";

import "./Profile.css";
import TabButton from "./TabButton";

let today = new Date().toLocaleDateString();
let time = new Date().toLocaleTimeString();

const wellCome = [
    "Chào mừng bạn đến với thế giới React!",
    "Rất vui được chào đón bạn đến thế giới React",
    "Chúng ta sẽ được học các kiến thức thú vị về React",
];

const randomTitle = () => {
    return Math.floor(Math.random() * wellCome.length)
}

const Profile = () => {

    const handleClick = () => {
        alert("Nut da duoc click")
    }
    let title = wellCome[randomTitle()]
    console.log(data)
    return (
        <>
            <h1>{title}</h1>
            <p>Hôm nay là: <strong>{today}</strong> Thời gian hiện tại : <strong>{time}</strong></p>
            {/* <img src={pic} alt="" /> */}
            <section id="examples">
                <h2>Examples</h2>
                <menu>
                    <TabButton onSelect={handleClick}>Components</TabButton>
                    <TabButton onSelect={handleClick}>JSX</TabButton>
                    <TabButton onSelect={handleClick}>Props</TabButton>
                    <TabButton onSelect={handleClick}>State</TabButton>
                </menu>
            </section>
            <div>
                {/* <MainContent {...data[0]}/>
            <MainContent {...data[3]}/>
            <MainContent {...data[1]}/>
            <MainContent {...data[2]}/> */}
                <div>
                    {data.map((item, index) => (
                        <MainContent key={index} {...item} />
                    ))}
                </div>




            </div>
        </>
    );
};
export default Profile