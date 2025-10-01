export class TaskDetails {
    id: string;
    description: string;
    createdOn: string;
    priority: Priority;
}

export enum Priority {
    Low,
    Medium,
    High
}