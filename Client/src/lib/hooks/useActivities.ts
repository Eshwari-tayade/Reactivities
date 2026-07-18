import { useQuery,useMutation, useQueryClient } from "@tanstack/react-query";
import agent from "../api/agent";

export const useActivities =() => {
const { data: activities, isPending } = useQuery({
    queryKey: ["activities"],
    queryFn: async () => {
      // const response = await axios.get<Activity[]>(  // using axios
      //   "https://localhost:5001/api/Activities",
      // );
      const response = await agent.get<Activity[]>('/activities'); //using axios in such way that we dont need to use full URL as its using agent which contains the baseURL
      return response.data;
    },
  });

  const queryClient = useQueryClient();
  const updateActivity = useMutation ({
    mutationFn: async(activity : Activity) => {
      await agent.put('/activities', activity)
    },
    onSuccess: async() => {
      await queryClient.invalidateQueries({ queryKey: ['activities']})
    }
  })

  const createActivity = useMutation({
    mutationFn: async(activity : Activity) => {
      await agent.post('/activities', activity)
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
    deleteActivity
  }
}