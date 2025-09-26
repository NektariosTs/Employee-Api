import { Skills } from "./skills";

export interface Employee {
  id:string;
  first_name:string;
  last_name:string;
  email:string;
  position:string;
  department:string;
  salary:number;
  skills:Skills[];
}
