import { Component, input, output } from '@angular/core';
import { PlantFilterDto } from '../../models/filter.interface';
import { TranslateModule } from '@ngx-translate/core';
import { ManyPlantAttributesDto } from '../../models/category.interface';

@Component({
  selector: 'app-filter-plants',
  imports: [TranslateModule],
  templateUrl: './filter-plants.html',
  styleUrl: './filter-plants.css',
})
export class FilterPlants {
  filter = input.required<PlantFilterDto>();
  multiReference = input.required<ManyPlantAttributesDto | null>();
  filterChange = output<PlantFilterDto>();

  // custom checkbox for arrays
  onCheckBoxChange(type: 'soilType' | 'habits' | 'seasons', id: number){
    const current = this.filter();
    var currentValues = current[type] ?? [];

    const newValues = currentValues.includes(id)
        ? currentValues.filter(val => val !== id)
        : [...currentValues, id];

    this.filterChange.emit({
      ...current,
      [type]: newValues
    });
  }

  isSelected(type: 'soilType' | 'habits' | 'seasons', id: number): boolean {
    return this.filter()[type]?.includes(id) ?? false;
  }

  updateLowMaintenance(checked: boolean){
    this.filterChange.emit(({
      ...this.filter(),
      isLowMaintenance: checked
    }))
  };
}
