import axios from "axios";
import { store } from "../stores/store";
import type { configure } from "mobx";
import { toast } from "react-toastify";

const sleep = (delay: number) =>{
    return new  Promise(resolve =>{
        setTimeout(resolve,delay);
    })
}
const agent = axios.create({
    // baseURL: 'https://localhost:5001/api'
    baseURL: import.meta.env.VITE_API_URL
})

agent.interceptors.request.use(config => {
    store.uiStore.isBusy();
    return config;
})

agent.interceptors.response.use(
    async response => {
    await sleep(1000);
    store.uiStore.isIdle();
    return response;
    },
    async error => {
        await sleep(1000);
        store.uiStore.isIdle();
        const {status} = error.response;
        switch (status) {
            case 400:
                toast.error("Bad request - 400");
                break;

            case 401:
                toast.error("Unauthorized - 401");
                break;
            case 404:
                toast.error("Not found - 404");
                break;
            case 500:
                toast.error("Server error - 500");
                break;  
        }
        return Promise.reject(error);
    }
);

export default agent;