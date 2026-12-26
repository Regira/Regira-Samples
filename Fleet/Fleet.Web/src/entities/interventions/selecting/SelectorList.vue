<template>
    <div class="entity-list">
        <div class="row fw-bold border-bottom pb-2">
            <div class="col-auto"></div>
            <div class="col-3">{{ $t("date") }}</div>
            <div class="col">{{ $t("vehicle") }}</div>
            <div class="col-3 d-none d-md-block">{{ $t("status") }}</div>
            <div class="col-2 text-end">{{ $t("cost") }}</div>
        </div>
        <div v-for="item in items" :key="item.$id" class="row border-bottom py-2" :class="{ 'is-selected': isSelected(item) }">
            <div class="col-auto">
                <IconButton
                    :icon="isSelected(item) ? 'selected' : 'select'"
                    :aria-label="$t('select')"
                    :aria-pressed="isSelected(item)"
                    @click="handleSelect(item)"
                />
            </div>
            <div class="col-3">{{ fmtDay(item.scheduledDate) }}</div>
            <div class="col text-truncate">{{ item.vehicle?.licensePlate }} <small class="text-secondary">{{ item.supplier?.title }}</small></div>
            <div class="col-3 d-none d-md-block">{{ item.status }}</div>
            <div class="col-2 text-end fleet-num">{{ fmtMoney(item.totalCost) }}</div>
        </div>
    </div>
</template>

<script setup lang="ts">
import { computed } from "vue"
import { IconButton } from "@regira/modules/vue/ui"
import type { OverviewEmits } from "@regira/modules/vue/entities"
import { fmtDay, fmtMoney } from "@/infrastructure/domain"
import type Entity from "../data/Entity"
import useEntityStore from "../data/store"

interface Emits extends /* @vue-ignore */ OverviewEmits<Entity> {
    select: [selected?: Entity]
    "update:modelValue": [Array<Entity>]
}
const emit = defineEmits<Emits>()
const props = defineProps<{ modelValue?: Array<Entity>; selected?: Entity }>()

const isSelected = computed(() => (item: Entity) => item.$id == props.selected?.$id)
const { fromPool } = useEntityStore()
const items = computed<Array<Entity>>({ get: () => fromPool(props.modelValue || []), set: (value) => emit("update:modelValue", value) })

function handleSelect(item?: Entity) {
    emit("select", item?.$id !== props.selected?.$id ? item : undefined)
}
</script>
