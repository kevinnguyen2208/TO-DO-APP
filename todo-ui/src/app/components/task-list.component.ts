import { Component, ElementRef, OnInit, ViewChild, signal, computed } from '@angular/core';
import { SystemService } from '../services/system.service';
import { Priority, TaskDetails } from '../models/task-details.model';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { NgbModal } from '@ng-bootstrap/ng-bootstrap';

@Component({
  standalone: true,
  selector: 'app-task-list',
  templateUrl: './task-list.component.html',
  styles: [],
  imports: [
    CommonModule,
    FormsModule      
  ],
})
export class TaskListComponent implements OnInit {
    @ViewChild('taskModal') taskModal: ElementRef | undefined;
    
    // Use signals for reactive state
    tasks = signal<TaskDetails[]>([]);
    selectedTaskIds = signal<string[]>([]);
    task = signal<TaskDetails>(new TaskDetails());

    // Computed signal for selected count
    selectedCount = computed(() => this.selectedTaskIds().length);

    priorityOptions: { id: Priority, name: string }[] = 
    [
        { id: Priority.Low, name: 'Low' }, 
        { id: Priority.Medium, name: 'Medium' }, 
        { id: Priority.High, name: 'High' }
    ];

    constructor(
        private service: SystemService,
        private modal: NgbModal
    ) {}

    ngOnInit() {
        this.getAllTasks();
    }

    getAllTasks() {
        this.service.getAllTasks().subscribe((res) => {
            this.tasks.set(res); 
        });
    }

    getPriorityClass(priority: Priority): string {
        switch (priority) {
            case Priority.High:
                return 'red';
            case Priority.Medium:
                return 'blue';
            case Priority.Low:
            default:
                return 'green';
        }
    }

    enumToString(priority: Priority): string {
        switch (priority) {
            case Priority.High:
                return 'High';
            case Priority.Medium:
                return 'Medium';
            case Priority.Low:
            default:
                return 'Low';
        }
    }

    openModal() {
        this.task.set(new TaskDetails());
        this.modal.open(this.taskModal, { 
            centered: true, 
            ariaLabelledBy: 'modal-basic-title', 
            size: 'lg' 
        });
    }

    addTask() {
        this.service.addTask(this.task()).subscribe(() => {
            this.getAllTasks();
            this.closeModal();
        });
    }

    closeModal() {
        this.modal.dismissAll();
    }

    toggleSelection(taskId: string) {
        const current = this.selectedTaskIds();
        const index = current.indexOf(taskId);
        
        if (index === -1) {
            this.selectedTaskIds.set([...current, taskId]);
        } else {
            this.selectedTaskIds.set(current.filter(id => id !== taskId));
        }
    }

    isSelected(taskId: string): boolean {
        return this.selectedTaskIds().includes(taskId);
    }

    deleteSelectedTasks() {
        this.service.deleteTasks(this.selectedTaskIds()).subscribe(() => {
            this.selectedTaskIds.set([]);
            this.getAllTasks();
        });
    }
}