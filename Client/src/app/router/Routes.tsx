import { createBrowserRouter } from "react-router";
import App from "../layouts/App.tsx";
import ActivityForm from "../../features/activities/form/ActivityForm.tsx";
import HomePage from "../../features/home/HomePage.tsx";
import ActivityDashboard from "../../features/activities/dashboard/ActivityDashboard.tsx";
import ActivityDetailsPage from "../../features/activities/details/ActivityDetailsPage.tsx";
import Counter from "../../features/counter/Counter.tsx";
import TestErrors from "../../features/errors/TestError.tsx";

export const router = createBrowserRouter([
  {
    path: "/",
    element: <App />,
    children: [
      { path: "", element: <HomePage /> },
      { path: "activities", element: <ActivityDashboard /> },
      { path: "activities/:id", element: <ActivityDetailsPage /> },
      { path: "createActivity", element: <ActivityForm key="create" /> },
      { path: "manage/:id", element: <ActivityForm /> },
      { path: "counter", element: <Counter /> },
      { path: "errors", element: <TestErrors /> },
    ],
  },
]);
