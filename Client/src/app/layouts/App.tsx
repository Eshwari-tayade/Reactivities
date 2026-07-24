//import reactLogo from "./assets/react.svg";
// import viteLogo from "./assets/vite.svg";
// import heroImg from "./assets/hero.png";
// import "./App.css";
import { Container, CssBaseline, Box } from "@mui/material";
//import { useState } from "react";
import Navbar from "./Navbar";
//import ActivityDashboard from "../../features/activities/dashboard/ActivityDashboard";
import { Outlet } from "react-router";
//import { useActivities } from "../../lib/hooks/useActivities";
function App() {
  // //const [activities, setActivities] = useState<Activity[]>([]);//
  // const [selectedActivity, setSelectedActivity] = useState<
  //   Activity | undefined
  // >(undefined);
  //const [editMode, setEditMode] = useState(false);

  //const { activities, isPending } = useActivities();
  // useEffect(() => {
  //   axios
  //     .get<Activity[]>("https://localhost:5001/api/Activities")
  //     .then((response) => setActivities(response.data));
  //   // fetch("https://localhost:5001/api/Activities")
  //   //   .then((response) => response.json())
  //   //   .then((data) => setActivities(data));
  // }, []);

  // const handleSelectedActivity = (id: string) => {
  //   const activity = activities?.find((x) => x.id === id);

  //   if (activity) {
  //     setSelectedActivity(activity);
  //   }
  // };

  // const handleCancelSelectedActivity = () => {
  //   setSelectedActivity(undefined);
  // };

  // const handleOpenForm = (id?: string) => {
  //   if (id) handleSelectedActivity(id);
  //   else handleCancelSelectedActivity();

  //   setEditMode(true);
  // };

  // const handleCloseForm = () => {
  //   setEditMode(false);
  // };

  //can achieve through update activity hook
  // const handleSubmitForm = (activity: Activity) => {
  //   // if (activity.id) {
  //   //   setActivities(
  //   //     activities.map((x) => (x.id === activity.id ? activity : x)),
  //   //   );
  //   // } else {
  //   //   const newActivity = { ...activity, id: activities.length.toString() };
  //   //   setSelectedActivity(newActivity);
  //   //   setActivities([...activities, newActivity]);
  //   // }
  //   console.log(activity);
  //   setEditMode(false);
  // };

  // const handleDelete = (id: string) => {
  //   //setActivities(activities.filter((x) => x.id !== id));
  //   console.log(id);
  // };

  return (
    <Box sx={{ bgcolor: "#eeeeee", minHeight: "100vh" }}>
      <CssBaseline />
      {/* <Navbar openForm={handleOpenForm} /> */}
      <Navbar />
      <Container maxWidth="xl" sx={{ mt: 3 }}>
        <Outlet />
        {/* {!activities || isPending ? (
          <Typography>Loading....</Typography>
        ) : (
          
          // activities={activities}//removing as we gonna handle this in other way and our routing also dont need prop drilling
          // selectActivity={handleSelectedActivity}
          // cancelSelectActivity={handleCancelSelectedActivity}
          // selectedActivity={selectedActivity}
          // editMode={editMode}
          // openForm={handleOpenForm}
          // closeForm={handleCloseForm}
          //submitForm={handleSubmitForm}
          //deleteActivity={handleDelete}
        )} */}
      </Container>
    </Box>
  );
}

export default App;
