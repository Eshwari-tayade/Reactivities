import { useQuery,useMutation, useQueryClient } from "@tanstack/react-query";
import agent from "../api/agent";
import { useLocation } from "react-router";

export const useActivities =(id? : string) => {

  console.log("Entered useActivities hook");
  const location = useLocation();
const { data: activities, isPending } = useQuery({
    queryKey: ["activities"],//cache
    queryFn: async () => {
      // const response = await axios.get<Activity[]>(  // using axios
      //   "https://localhost:5001/api/Activities",
      // );
      const response = await agent.get<Activity[]>('/activities'); //using axios in such way that we dont need to use full URL as its using agent which contains the baseURL
      return response.data;
    },
    enabled: !id && location.pathname === '/activities'
  });

  const {data: activity, isLoading : isLoadingActivity } = useQuery({
    queryKey: ["actities",id],
    queryFn: async () => {
      const response = await agent.get<Activity>(`/activities/${id}`);
      return response.data;
    },
    enabled: !!id, //this query will only run if id is not null or undefined 
  })

  const queryClient = useQueryClient();
  const updateActivity = useMutation ({
    
    mutationFn: async(activity : Activity) => {
      console.log("Entered updateActivity mutation");
      await agent.put('/activities', activity)
    },
    onSuccess: async() => {
      await queryClient.invalidateQueries({ queryKey: ['activities']})
    }
  })

  const createActivity = useMutation({
    mutationFn: async(activity : Activity) => {
      console.log("Entered createActivity mutation");
      const response =  await agent.post('/activities', activity)
      return response.data;
    },
    onSuccess: async() => {
      await queryClient.invalidateQueries({ queryKey: ['activities']})
    }
  })

  const deleteActivity= useMutation({
    mutationFn: async(id : string) => {
      await agent.delete(`/activities/${id}`)
    },
    onSuccess: async() => {
      await queryClient.invalidateQueries({ queryKey: ['activities']})//for updating the list of activities after deleting an activity
    }
  })

  return{
    activities,
    isPending,
    updateActivity,
    createActivity,
    deleteActivity,
    activity,
    isLoadingActivity
  }
}