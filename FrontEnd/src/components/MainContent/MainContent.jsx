

const MainContent = ({image,title,desc}) => {

    return(
        <>
        <li>
            <img src={image} alt="" />
            <h2>{title}</h2>
            <p>{desc}</p>
        </li>
        </>
    )
}

export default MainContent