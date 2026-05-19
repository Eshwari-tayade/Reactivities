//import reactLogo from "./assets/react.svg";
// import viteLogo from "./assets/vite.svg";
// import heroImg from "./assets/hero.png";
// import "./App.css";
import { List, ListItem, ListItemText, Typography } from "@mui/material";
import axios from "axios";
import { useEffect, useState } from "react";
function App() {
  const [activities, setActivities] = useState<Activity[]>([]);

  useEffect(() => {
    axios
      .get<Activity[]>("https://localhost:5001/api/Activities")
      .then((response) => setActivities(response.data));
    // fetch("https://localhost:5001/api/Activities")
    //   .then((response) => response.json())
    //   .then((data) => setActivities(data));
  }, []);
  return (
    <>
      <Typography variant="h3">Reactivities</Typography>
      <List>
        {activities.map((activity) => (
          <ListItem key={activity.id}>
            <ListItemText> {activity.title} </ListItemText>
          </ListItem>
        ))}
      </List>
    </>
  );
}

export default App;
