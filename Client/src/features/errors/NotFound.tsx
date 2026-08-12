import { SearchOff } from "@mui/icons-material";
import { Button, Paper } from "@mui/material";
import { Link } from "react-router";

export default function NotFound() {
  return (
    <Paper
      sx={{
        height: 400,
        display: "flex",
        flexDirection: "column",
        justifyContent: "center",
        alignItems: "center",
      }}
    >
      <SearchOff sx={{ fontSize: 100 }} />
      <h1>Oops - we've looked everywhere but we could not find this page</h1>
      <Button component={Link} to="/activities" color="primary">
        Return to the Activities
      </Button>
    </Paper>
  );
}
