import Grid from "@mui/material/Grid";
import ActivityList from "./ActivityList";
import ActivityDetails from "../details/ActivityDetails";
import ActivityForm from "../form/ActivityForm";
import { useActivities } from "../../../lib/hooks/useActivities";
// type Props = {
//   activities: Activity[];
//   selectActivity: (id: string) => void;
//   cancelSelectActivity: () => void;
//   selectedActivity?: Activity;
//   editMode: boolean;
//   openForm: (id: string) => void;
//   closeForm: () => void;
//   submitForm: (activity: Activity) => void;
//   //deleteActivity: (id: string) => void;
// };

export default function ActivityDashboard() {
  return (
    <Grid container spacing={3}>
      <Grid size={7}>
        <ActivityList
        //activities={activities}
        //selectActivity={selectActivity}
        //deleteActivity={deleteActivity}
        />
      </Grid>
      <Grid size={5}>
        Activity Filters goes here
        {/* {selectedActivity &&
          !editMode && ( //conditional rendering
            <ActivityDetails
              selectedActivity={selectedActivity}
              cancelSelectActivity={cancelSelectActivity}
              openForm={openForm}
            />
          )}
        {editMode && (
          <ActivityForm
            closeForm={closeForm}
            activity={selectedActivity}
            //submitForm={submitForm}
          />
        )} */}
      </Grid>
    </Grid>
  );
}
