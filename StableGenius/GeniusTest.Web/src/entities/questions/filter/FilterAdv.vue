<template>
    <div class="adv-filter">
        <div class="row">
            <div class="col mb-2" v-if="resultCount != null">
                <span class="text-info">{{ resultCount }} {{ $t("results") }}</span>
                <small v-if="filterIsActive" class="ms-2 italic-muted">({{ $t("filtersAreApplied") }})</small>
            </div>
            <div class="col mb-2 text-end">
                <IconButton icon="clear" :aria-label="$t('clear')" @click="handleReset" />
            </div>
        </div>

        <input v-model.lazy.trim="searchObject.q" class="form-control mb-2" :placeholder="$t('keywords')" @change="handleUpdate" />

        <div class="row g-2 mb-2">
            <div class="col-sm-6">
                <select v-model="searchObject.type" class="form-select" @change="handleUpdate">
                    <option :value="undefined">{{ $t("allTypes") }}</option>
                    <option v-for="t in Object.values(QuestionType)" :key="t" :value="t">{{ $t("type" + t) }}</option>
                </select>
            </div>
            <div class="col-sm-6">
                <select v-model="searchObject.category" class="form-select" @change="handleUpdate">
                    <option :value="undefined">{{ $t("allCategories") }}</option>
                    <option v-for="c in Object.values(QuestionCategory)" :key="c" :value="c">{{ $t("category" + c) }}</option>
                </select>
            </div>
        </div>
        <NullableCheckBox v-model="searchObject.isActive" id="questionIsActive" :label="$t('isActive')" @update:modelValue="handleUpdate" />
    </div>
</template>

<script setup lang="ts">
import { IconButton, NullableCheckBox } from "@regira/modules/vue/ui"
import { useFilter, type FilterEmits } from "@regira/modules/vue/entities"
import { QuestionCategory, QuestionType } from "../data/Entity"
import SearchObject from "./SearchObject"

interface Emits extends /* @vue-ignore */ FilterEmits<SearchObject> {}
const emit = defineEmits<Emits & { "update:modelValue": (v: SearchObject) => true; filter: (v: SearchObject) => true; close: () => void }>()
defineProps<{ resultCount?: number }>()

const searchObject = defineModel<SearchObject>({ required: true })
const { handleReset, handleUpdate, filterIsActive } = useFilter({ searchObject, emit, Constructor: SearchObject })
</script>
