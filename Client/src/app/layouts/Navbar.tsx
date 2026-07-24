import { Group } from "@mui/icons-material";
import {
  Box,
  AppBar,
  Toolbar,
  Typography,
  Container,
  Button,
} from "@mui/material";
import { NavLink } from "react-router";
import MenuItemLink from "../shared/components/MenuItemLink";

// type Props = {
//   openForm: (id: string) => void;
// };
export default function Navbar() {
  return (
    <Box sx={{ flexGrow: 1 }}>
      <AppBar
        position="static"
        sx={{
          backgroundImage:
            "linear-gradient(135deg, #182a73 0%, #218aae 69%, #20a7ac 89%)",
        }}
      >
        <Container maxWidth="xl">
          <Toolbar sx={{ display: "flex", justifyContent: "space-between" }}>
            <Box sx={{ display: "flex", gap: 2 }}>
              <Group fontSize="large" />
              <Typography
                component={NavLink}
                to="/"
                variant="h4"
                sx={{
                  color: "inherit",
                  textDecoration: "none",
                  fontWeight: "bold",
                }}
              >
                Reactivities
              </Typography>
            </Box>
            <Box
              sx={{
                display: "flex",
                fontSize: "1.2rem",
                textTransform: "uppercase",
                fontWeight: "bold",
              }}
            >
              <MenuItemLink to="/activities">Activities</MenuItemLink>
              <MenuItemLink to="/createActivity">Create Activity</MenuItemLink>
            </Box>
            <Button
              size="large"
              variant="contained"
              color="warning"
              //onClick={openForm}
              onClick={() => {}}
            >
              User Name
            </Button>
          </Toolbar>
        </Container>
      </AppBar>
    </Box>
  );
}
