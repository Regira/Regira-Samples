import type { AxiosInstance } from "axios"
import { EntityServiceBase, type IConfig } from "@regira/modules/vue/entities"
import Session from "../sessions/Entity"
import Entity from "./Entity"

export class EntityService extends EntityServiceBase<Entity> {
    constructor(axios: AxiosInstance, config: IConfig) {
        super(axios, config)
    }

    // idempotent: returns an existing instance untouched, lifts the owned sessions only while they are plain JSON
    override toEntity(item: object): Entity {
        const e = item instanceof Entity ? item : Object.assign(this.createInstance(Entity as new () => Entity), item || {})
        if (e.sessions?.some((row) => !(row instanceof Session))) e.sessions = e.sessions.map((row) => Session.create(row))
        return e
    }
}

export default EntityService
